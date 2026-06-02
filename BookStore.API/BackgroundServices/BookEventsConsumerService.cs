using BookStore.Core.Options;
using Confluent.Kafka;
using Microsoft.Extensions.Options;

namespace BookStore.API.BackgroundServices;

public class BookEventsConsumerService : BackgroundService
{
    private readonly IConsumer<string, string> _consumer;
    private readonly ILogger<BookEventsConsumerService> _logger;

    public BookEventsConsumerService(IOptions<KafkaOptions> options, ILogger<BookEventsConsumerService> logger)
    {
        _logger = logger;

        var kafkaOptions = options.Value;

        _consumer = new ConsumerBuilder<string, string>(new ConsumerConfig
        {
            BootstrapServers = kafkaOptions.BootstrapServers,
            GroupId = "bookstore-consumer-group",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = true
        }).Build();

        _consumer.Subscribe(new[] { kafkaOptions.BookCreatedTopic, kafkaOptions.BookDeletedTopic });
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = _consumer.Consume(TimeSpan.FromSeconds(1));

                if (result is not null)
                {
                    _logger.LogInformation(
                        "Kafka message consumed from {Topic}. Key: {Key}. Value: {Value}",
                        result.Topic,
                        result.Message.Key,
                        result.Message.Value);
                }
            }
            catch (ConsumeException exception)
            {
                _logger.LogError(exception, "Kafka consume failed");
            }

            await Task.Yield();
        }
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        _consumer.Close();

        return base.StopAsync(cancellationToken);
    }

    public override void Dispose()
    {
        _consumer.Dispose();
        base.Dispose();
    }
}

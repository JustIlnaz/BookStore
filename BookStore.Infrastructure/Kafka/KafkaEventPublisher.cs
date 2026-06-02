using System.Text.Json;
using BookStore.Core.Abstractions;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;

namespace BookStore.Infrastructure.Kafka;

public class KafkaEventPublisher : IEventPublisher
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IProducer<string, string> _producer;
    private readonly ILogger<KafkaEventPublisher> _logger;

    public KafkaEventPublisher(IProducer<string, string> producer, ILogger<KafkaEventPublisher> logger)
    {
        _producer = producer;
        _logger = logger;
    }

    public async Task PublishAsync<T>(string topic, T message, CancellationToken ct = default)
    {
        try
        {
            var payload = JsonSerializer.Serialize(message, JsonOptions);

            await _producer.ProduceAsync(
                topic,
                new Message<string, string>
                {
                    Key = Guid.NewGuid().ToString(),
                    Value = payload
                },
                ct);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to publish Kafka message to topic {Topic}", topic);
        }
    }
}

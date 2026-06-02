using BookStore.Core.Abstractions;
using BookStore.Core.Options;
using BookStore.Infrastructure.Kafka;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace BookStore.Infrastructure.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<KafkaOptions>(configuration.GetSection(KafkaOptions.SectionName));
        services.Configure<RedisOptions>(configuration.GetSection(RedisOptions.SectionName));
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddSingleton<IProducer<string, string>>(serviceProvider =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<KafkaOptions>>().Value;

            return new ProducerBuilder<string, string>(new ProducerConfig
            {
                BootstrapServers = options.BootstrapServers
            }).Build();
        });

        services.AddScoped<IEventPublisher, KafkaEventPublisher>();
        RegisterConsumerService(services);

        return services;
    }

    private static void RegisterConsumerService(IServiceCollection services)
    {
        var consumerServiceType = Type.GetType("BookStore.API.BackgroundServices.BookEventsConsumerService, BookStore.API");

        if (consumerServiceType is null || !typeof(IHostedService).IsAssignableFrom(consumerServiceType))
        {
            return;
        }

        services.AddSingleton(typeof(IHostedService), serviceProvider =>
            (IHostedService)ActivatorUtilities.CreateInstance(serviceProvider, consumerServiceType));
    }
}

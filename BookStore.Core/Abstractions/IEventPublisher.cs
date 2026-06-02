namespace BookStore.Core.Abstractions;

public interface IEventPublisher
{
    Task PublishAsync<T>(string topic, T message, CancellationToken ct = default);
}

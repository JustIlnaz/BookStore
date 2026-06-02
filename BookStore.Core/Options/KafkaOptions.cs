namespace BookStore.Core.Options;

public class KafkaOptions
{
    public const string SectionName = "Kafka";

    public string BootstrapServers { get; init; } = string.Empty;

    public string BookCreatedTopic { get; init; } = string.Empty;

    public string BookDeletedTopic { get; init; } = string.Empty;
}

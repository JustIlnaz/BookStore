namespace BookStore.Core.Events;

public record BookCreatedEvent(Guid BookId, string Title, decimal Price, DateTime OccurredAt);

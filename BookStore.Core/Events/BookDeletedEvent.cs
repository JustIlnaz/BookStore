namespace BookStore.Core.Events;

public record BookDeletedEvent(Guid BookId, DateTime OccurredAt);

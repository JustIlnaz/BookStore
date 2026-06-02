using BookStore.Core.Abstractions;
using BookStore.Core.Events;
using BookStore.Core.Models;
using BookStore.Core.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BookStore.Application.Services;

public class BooksService : IBooksService
{
    private const string BooksCacheKey = "books:all";
    private static readonly TimeSpan BooksCacheTtl = TimeSpan.FromMinutes(5);

    private readonly IBookRepository _booksRepository;
    private readonly ICacheService _cacheService;
    private readonly IEventPublisher _eventPublisher;
    private readonly KafkaOptions _kafkaOptions;
    private readonly ILogger<BooksService> _logger;

    public BooksService(
        IBookRepository bookRepository,
        ICacheService cacheService,
        IEventPublisher eventPublisher,
        IOptions<KafkaOptions> kafkaOptions,
        ILogger<BooksService> logger)
    {
        _booksRepository = bookRepository;
        _cacheService = cacheService;
        _eventPublisher = eventPublisher;
        _kafkaOptions = kafkaOptions.Value;
        _logger = logger;
    }

    public async Task<List<Book>> GetAllBooks(CancellationToken ct = default)
    {
        var cachedBooks = await _cacheService.GetAsync<List<Book>>(BooksCacheKey, ct);

        if (cachedBooks is not null)
        {
            return cachedBooks;
        }

        var books = await _booksRepository.Get(ct);
        await _cacheService.SetAsync(BooksCacheKey, books, BooksCacheTtl, ct);

        return books;
    }

    public async Task<Guid> CreateBook(Book book, CancellationToken ct = default)
    {
        var bookId = await _booksRepository.Create(book, ct);
        await _cacheService.RemoveAsync(BooksCacheKey, ct);

        await _eventPublisher.PublishAsync(
            _kafkaOptions.BookCreatedTopic,
            new BookCreatedEvent(book.Id, book.Title, book.Price, DateTime.UtcNow),
            ct);

        _logger.LogInformation("Book {BookId} created", bookId);

        return bookId;
    }

    public async Task<Guid> UpdateBook(Guid id, string title, string description, decimal price, CancellationToken ct = default)
    {
        var bookId = await _booksRepository.Update(id, title, description, price, ct);
        await _cacheService.RemoveAsync(BooksCacheKey, ct);

        return bookId;
    }

    public async Task<Guid> DeleteBook(Guid id, CancellationToken ct = default)
    {
        var bookId = await _booksRepository.Delete(id, ct);
        await _cacheService.RemoveAsync(BooksCacheKey, ct);

        await _eventPublisher.PublishAsync(
            _kafkaOptions.BookDeletedTopic,
            new BookDeletedEvent(bookId, DateTime.UtcNow),
            ct);

        _logger.LogInformation("Book {BookId} deleted", bookId);

        return bookId;
    }
}

using BookStore.Core.Models;

namespace BookStore.Core.Abstractions;

public interface IBooksService
{
    Task<List<Book>> GetAllBooks(CancellationToken ct = default);
    Task<Guid> CreateBook(Book book, CancellationToken ct = default);
    Task<Guid> UpdateBook(Guid id, string title, string description, decimal price, CancellationToken ct = default);
    Task<Guid> DeleteBook(Guid id, CancellationToken ct = default);
}

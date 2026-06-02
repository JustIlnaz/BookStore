using BookStore.Core.Models;

namespace BookStore.Core.Abstractions;

public interface IBookRepository
{
    Task<Guid> Create(Book book, CancellationToken ct = default);
    
    Task<Guid> Delete(Guid id, CancellationToken ct = default);

    Task<List<Book>> Get(CancellationToken ct = default);
    
    Task<Guid> Update(Guid id, string title, string description, decimal price, CancellationToken ct = default);

}

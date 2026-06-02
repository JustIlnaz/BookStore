using BookStore.Core.Abstractions;
using BookStore.Core.Exceptions;
using BookStore.Core.Models;
using BookStore.DataAccess.Data;
using BookStore.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.DataAccess.Repositories;

public class BookRepository : IBookRepository
{
    private readonly BookStoreDbContext _context;

    public BookRepository(BookStoreDbContext context)
    {
        _context = context;
    }

    public async Task<List<Book>> Get(CancellationToken ct = default)
    {
        var bookEntities = await _context.Books
            .AsNoTracking()
            .ToListAsync(ct);

        return bookEntities
            .Select(x => Book.Create(x.Id, x.Title, x.Description, x.Price).Book)
            .ToList();
    }

    public async Task<Guid> Create(Book book, CancellationToken ct = default)
    {
        var bookEntity = new BookEntity
        {
            Id = book.Id,
            Title = book.Title,
            Description = book.Description,
            Price = book.Price
        };

        await _context.Books.AddAsync(bookEntity, ct);
        await _context.SaveChangesAsync(ct);

        return bookEntity.Id;
    }

    public async Task<Guid> Update(Guid id, string title, string description, decimal price, CancellationToken ct = default)
    {
        var updatedRows = await _context.Books
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Title, title)
                .SetProperty(x => x.Description, description)
                .SetProperty(x => x.Price, price), ct);

        if (updatedRows == 0)
        {
            throw new NotFoundException($"Book with id '{id}' not found");
        }

        return id;
    }

    public async Task<Guid> Delete(Guid id, CancellationToken ct = default)
    {
        var deletedRows = await _context.Books
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync(ct);

        if (deletedRows == 0)
        {
            throw new NotFoundException($"Book with id '{id}' not found");
        }

        return id;
    }
}

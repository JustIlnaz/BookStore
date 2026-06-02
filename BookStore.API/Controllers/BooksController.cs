using BookStore.API.Contracts;
using BookStore.Core.Abstractions;
using BookStore.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BooksController : ControllerBase
{
    private readonly IBooksService _booksService;

    public BooksController(IBooksService booksService)
    {
        _booksService = booksService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<BooksResponse>>> GetBooks(CancellationToken ct)
    {
        var books = await _booksService.GetAllBooks(ct);

        var response = books.Select(b => new BooksResponse(b.Id, b.Title, b.Description, b.Price));

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> CreateBook([FromBody] BooksRequest request, CancellationToken ct)
    {
        var (book, error) = Book.Create(
            Guid.NewGuid(),
            request.Title,
            request.Description,
            request.Price);

        if (!string.IsNullOrEmpty((error)))
        {
            return BadRequest(error);
        }

        var bookId = await _booksService.CreateBook(book, ct);

        return Ok(bookId);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Guid>> UpdateBook(Guid id, [FromBody] BooksRequest request, CancellationToken ct)
    {
        var bookId = await _booksService.UpdateBook(id, request.Title, request.Description, request.Price, ct);
        
        return Ok(bookId);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<Guid>> DeleteBook(Guid id, CancellationToken ct)
    {
        return Ok(await _booksService.DeleteBook(id, ct));
    }
}
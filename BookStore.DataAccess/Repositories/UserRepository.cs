using BookStore.Core.Abstractions;
using BookStore.Core.Models;
using BookStore.DataAccess.Data;
using BookStore.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.DataAccess.Repositories;

public class UserRepository : IUserRepository
{
    private readonly BookStoreDbContext _context;

    public UserRepository(BookStoreDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        var entity = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email == normalizedEmail, ct);

        return entity is null
            ? null
            : User.Create(entity.Id, entity.Email, entity.PasswordHash, entity.Role);
    }

    public async Task AddAsync(User user, CancellationToken ct = default)
    {
        var entity = new UserEntity
        {
            Id = user.Id,
            Email = user.Email,
            PasswordHash = user.PasswordHash,
            Role = user.Role
        };

        await _context.Users.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
    }
}

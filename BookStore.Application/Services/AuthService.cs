using BookStore.Core.Abstractions;
using BookStore.Core.Exceptions;
using BookStore.Core.Models;
using Microsoft.Extensions.Logging;

namespace BookStore.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtProvider _jwtProvider;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUserRepository userRepository, IJwtProvider jwtProvider, ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _jwtProvider = jwtProvider;
        _logger = logger;
    }

    public async Task<string> RegisterAsync(string email, string password, CancellationToken ct = default)
    {
        var existingUser = await _userRepository.GetByEmailAsync(email, ct);

        if (existingUser is not null)
        {
            _logger.LogWarning("Registration failed for {Email}: user already exists", email);
            throw new UnauthorizedException("User already exists");
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
        var user = User.Create(Guid.NewGuid(), email, passwordHash);

        await _userRepository.AddAsync(user, ct);

        return _jwtProvider.GenerateToken(user);
    }

    public async Task<string> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByEmailAsync(email, ct);

        if (user is null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            _logger.LogWarning("Login failed for {Email}", email);
            throw new UnauthorizedException("Invalid email or password");
        }

        return _jwtProvider.GenerateToken(user);
    }
}

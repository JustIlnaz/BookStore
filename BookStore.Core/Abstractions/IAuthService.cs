namespace BookStore.Core.Abstractions;

public interface IAuthService
{
    Task<string> RegisterAsync(string email, string password, CancellationToken ct = default);

    Task<string> LoginAsync(string email, string password, CancellationToken ct = default);
}

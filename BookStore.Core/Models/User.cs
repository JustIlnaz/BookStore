namespace BookStore.Core.Models;

public class User
{
    public const string DefaultRole = "User";

    private User(Guid id, string email, string passwordHash, string role)
    {
        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
    }

    public Guid Id { get; }

    public string Email { get; }

    public string PasswordHash { get; }

    public string Role { get; }

    public static User Create(Guid id, string email, string passwordHash, string role = DefaultRole)
    {
        return new User(id, email.Trim().ToLowerInvariant(), passwordHash, role);
    }
}

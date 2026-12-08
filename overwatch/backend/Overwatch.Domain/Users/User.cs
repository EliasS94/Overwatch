using Overwatch.Domain.Enums;

namespace Overwatch.Domain.Users;

/// <summary>
/// User aggregate root. State is only mutable through the factory method or
/// explicit behavior methods so invariants are always enforced.
/// </summary>
public class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public UserRoles Role { get; private set; }

    /// <summary>Required by EF Core for materialization. Do not call directly.</summary>
    private User()
    {
    }

    public static User Create(string email, string passwordHash, UserRoles role = UserRoles.User)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        return new User
        {
            Id = Guid.NewGuid(),
            // Normalize so lookups are consistent regardless of provider collation
            // (PostgreSQL, unlike SQL Server, is case-sensitive by default).
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash,
            Role = role
        };
    }

    public void ChangePassword(string newPasswordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newPasswordHash);
        PasswordHash = newPasswordHash;
    }
}
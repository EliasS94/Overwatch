using Microsoft.AspNetCore.Identity;
using Overwatch.Application.Abstractions;

namespace Overwatch.Infrastructure.Auth;

/// <summary>
/// PBKDF2 password hashing via ASP.NET Core Identity's PasswordHasher,
/// wrapped so no other layer depends on Identity types.
/// </summary>
public sealed class IdentityPasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<object> _hasher = new();

    public string HashPassword(string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        return _hasher.HashPassword(user: null!, password);
    }

    public bool VerifyPassword(string passwordHash, string providedPassword)
    {
        if (string.IsNullOrWhiteSpace(passwordHash) || string.IsNullOrWhiteSpace(providedPassword))
            return false;

        PasswordVerificationResult result = _hasher.VerifyHashedPassword(null!, passwordHash, providedPassword);
        return result != PasswordVerificationResult.Failed;
    }
}
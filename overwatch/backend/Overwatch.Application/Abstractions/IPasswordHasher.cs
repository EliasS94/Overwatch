namespace Overwatch.Application.Abstractions;

/// <summary>Abstraction over password hashing so the algorithm stays an infrastructure concern.</summary>
public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string passwordHash, string providedPassword);
}
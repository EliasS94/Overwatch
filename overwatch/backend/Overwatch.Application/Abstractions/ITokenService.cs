using Overwatch.Domain.Users;

namespace Overwatch.Application.Abstractions;

/// <summary>Issues access tokens for authenticated users.</summary>
public interface ITokenService
{
    string GenerateToken(User user);
}
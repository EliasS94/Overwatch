using Overwatch.Domain.Exceptions;
using DomainUser = Overwatch.Domain.Users.User;

namespace Overwatch.Application.Users;

public interface IAuthService
{
    /// <summary>Verifies credentials and issues a token. Returns null when the credentials are invalid.</summary>
    Task<AuthResult?> LoginAsync(string email, string password, CancellationToken cancellationToken = default);

    /// <summary>Registers a new user with the standard User role.</summary>
    /// <exception cref="UserAlreadyExistsException">Thrown when the email is already registered.</exception>
    Task<DomainUser> RegisterAsync(string email, string password, CancellationToken cancellationToken = default);
}
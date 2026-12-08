using Overwatch.Application.Abstractions;
using Overwatch.Domain.Common;
using Overwatch.Domain.Enums;
using Overwatch.Domain.Exceptions;
using Overwatch.Domain.Users;

namespace Overwatch.Application.Users;

public sealed class AuthService(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ITokenService tokenService) : IAuthService
{
    public async Task<AuthResult?> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return null;

        User? user = await userRepository.GetUserByEmailAsync(email, cancellationToken);
        if (user is null || !passwordHasher.VerifyPassword(user.PasswordHash, password))
            return null;

        string token = tokenService.GenerateToken(user);
        return new AuthResult(user.Id, user.Email, user.Role, token);
    }

    public async Task<User> RegisterAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        string normalizedEmail = email.Trim().ToLowerInvariant();
        User? existing = await userRepository.GetUserByEmailAsync(normalizedEmail, cancellationToken);
        if (existing is not null)
            throw new UserAlreadyExistsException(normalizedEmail);

        User user = User.Create(normalizedEmail, passwordHasher.HashPassword(password), UserRoles.User);
        await userRepository.AddUserAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return user;
    }
}
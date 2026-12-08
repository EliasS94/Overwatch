namespace Overwatch.Domain.Users;

/// <summary>
/// Persistence abstraction for the User aggregate. Implementations stage changes
/// only; committing is the caller's responsibility via IUnitOfWork.
/// </summary>
public interface IUserRepository
{
    Task<User?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddUserAsync(User user, CancellationToken cancellationToken = default);
    Task DeleteUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
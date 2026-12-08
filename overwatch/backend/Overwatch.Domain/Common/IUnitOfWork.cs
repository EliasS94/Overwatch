namespace Overwatch.Domain.Common;

/// <summary>Commits all changes staged by repositories within the current unit of work.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
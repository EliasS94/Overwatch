using Overwatch.Domain.Common;

namespace Overwatch.Infrastructure.Data;

/// <summary>Thin wrapper that commits everything the repositories have staged.</summary>
public sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);
}
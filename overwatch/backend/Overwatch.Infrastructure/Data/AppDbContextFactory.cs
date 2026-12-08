using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Overwatch.Infrastructure.Data;

/// <summary>
/// Design-time factory used exclusively by the EF Core CLI (`dotnet ef migrations add`).
/// At runtime the connection string comes from appsettings via AddInfrastructure().
/// Override with the OVERWATCH_DESIGN_CONNECTION environment variable when targeting
/// a different database (e.g. LocalDB or PostgreSQL).
/// </summary>
public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    private const string DesignTimeConnectionString =
        "Server=localhost,1433;Database=OverwatchDb;User Id=sa;Password=Overwatch!Dev2026;TrustServerCertificate=True";

    public AppDbContext CreateDbContext(string[] args)
    {
        string connectionString =
            Environment.GetEnvironmentVariable("OVERWATCH_DESIGN_CONNECTION") ?? DesignTimeConnectionString;

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connectionString, b => b.MigrationsAssembly("Overwatch.Infrastructure"))
            .Options;

        return new AppDbContext(options);
    }
}
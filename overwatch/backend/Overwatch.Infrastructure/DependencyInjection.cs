using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Overwatch.Application.Abstractions;
using Overwatch.Domain.Common;
using Overwatch.Domain.Users;
using Overwatch.Infrastructure.Auth;
using Overwatch.Infrastructure.Data;
using Overwatch.Infrastructure.Users;

namespace Overwatch.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers EF Core (provider chosen via "Database:Provider": SqlServer | Postgres),
    /// repositories, unit of work and authentication infrastructure.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        string provider = configuration["Database:Provider"] ?? "SqlServer";
        string connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");

        services.AddDbContext<AppDbContext>(options =>
        {
            switch (provider.Trim().ToLowerInvariant())
            {
                case "sqlserver":
                    options.UseSqlServer(connectionString, b => b.MigrationsAssembly("Overwatch.Infrastructure"));
                    break;
                case "postgres":
                    options.UseNpgsql(connectionString, b => b.MigrationsAssembly("Overwatch.Infrastructure"));
                    break;
                default:
                    throw new InvalidOperationException(
                        $"Unsupported database provider '{provider}'. Use 'SqlServer' or 'Postgres'.");
            }
        });

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddSingleton<IPasswordHasher, IdentityPasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        return services;
    }
}
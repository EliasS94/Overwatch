using Microsoft.Extensions.DependencyInjection;
using Overwatch.Application.Users;

namespace Overwatch.Application;

public static class DependencyInjection
{
    /// <summary>Registers application-layer services (use cases).</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
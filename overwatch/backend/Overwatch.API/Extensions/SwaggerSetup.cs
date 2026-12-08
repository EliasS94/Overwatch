using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Overwatch.API.Extensions;

/// <summary>
/// Wires up the OpenAPI document (built-in .NET 10 generator) and a Swagger UI page
/// for interactive endpoint testing. Both are exposed in Development only.
/// </summary>
public static class SwaggerSetup
{
    /// <summary>Route of the generated OpenAPI JSON document.</summary>
    public const string DocumentPath = "/openapi/v1.json";

    /// <summary>Route prefix where the Swagger UI page is served.</summary>
    public const string UiPath = "swagger";

    /// <summary>Registers the OpenAPI document with API metadata and JWT bearer security support.</summary>
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            // Document-level: title/version/description + the "Bearer" security scheme.
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info = new OpenApiInfo
                {
                    Title = "Overwatch API",
                    Version = "v1",
                    Description = "Full-stack starter API: JWT authentication and user management. " +
                                  "Use POST /api/auth/login to obtain a token, then click Authorize and paste it to test protected endpoints."
                };

                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Enter the JWT token returned by POST /api/auth/login (the 'token' field, without the 'Bearer' prefix)."
                };

                return Task.CompletedTask;
            });

            // Operation-level: mark endpoints that require authorization so Swagger UI
            // shows a lock icon and attaches the token automatically.
            options.AddOperationTransformer<AuthorizationRequirementTransformer>();
        });

        return services;
    }

    /// <summary>Maps the OpenAPI document and Swagger UI (Development environment only).</summary>
    public static WebApplication UseSwaggerDocumentation(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
            return app;

        app.MapOpenApi();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint(DocumentPath, "Overwatch API v1");
            options.RoutePrefix = UiPath;
            options.DocumentTitle = "Overwatch API";
        });

        return app;
    }
}

/// <summary>
/// Adds a Bearer security requirement to every operation whose endpoint metadata
/// indicates authorization is required (i.e. [Authorize] without [AllowAnonymous]).
/// </summary>
internal sealed class AuthorizationRequirementTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata;

        bool requiresAuth = metadata.OfType<IAuthorizeData>().Any()
            && !metadata.OfType<IAllowAnonymous>().Any();

        if (requiresAuth)
        {
            operation.Security ??= [];

            // Microsoft.OpenApi 2.x: requirements are keyed by an OpenApiSecuritySchemeReference.
            // The host document is required so the reference serializes as "#/components/securitySchemes/Bearer".
            var schemeRef = new OpenApiSecuritySchemeReference("Bearer", context.Document);
            operation.Security.Add(new OpenApiSecurityRequirement { [schemeRef] = [] });
        }

        return Task.CompletedTask;
    }
}
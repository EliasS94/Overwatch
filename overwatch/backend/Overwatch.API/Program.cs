using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Overwatch.Application;
using Overwatch.Infrastructure;
using Overwatch.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add CORS policy
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(allowedOrigins!).AllowAnyHeader().AllowAnyMethod();
    });
});

// Application layer (use cases) and Infrastructure layer (EF Core, repositories, auth)
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();

// OpenAPI document + Swagger UI (Development only) — see Extensions/SwaggerSetup.cs
builder.Services.AddSwaggerDocumentation();

// JWT authentication — validates tokens issued by JwtTokenService (JwtSettings section)
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwtSettings["Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]!)),
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
builder.Services.AddAuthorization();

// Configure Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    // Fixed window limiter policy for authentication endpoints (login/register)
    options.AddPolicy("AuthLimiter", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 50,                 // Maximum 50 requests...
                Window = TimeSpan.FromMinutes(5), // ...per 5 minute window
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0                    // Reject excess requests immediately
            }));

    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "application/json";
        await context.HttpContext.Response.WriteAsync(
            "{\"message\": \"Too many authentication attempts. Please try again later.\"}",
            cancellationToken);
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwaggerDocumentation(); // no-op outside Development (maps /openapi/v1.json + /swagger)

// 1. HTTPS Redirection (Should be near the top to secure traffic immediately)
app.UseHttpsRedirection();

// 2. Routing (Must happen before CORS, Rate Limiting, Auth, and Endpoints)
app.UseRouting();

// 3. CORS (Must be after UseRouting and before MapControllers)
app.UseCors("AllowFrontend");

// 4. Rate Limiting (Usually placed after UseRouting so it can evaluate endpoints)
app.UseRateLimiter();

// 5. Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// 6. Map Endpoints
app.MapControllers();

app.Run();
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Overwatch.Application.Abstractions;
using Overwatch.Domain.Users;

namespace Overwatch.Infrastructure.Auth;

/// <summary>Issues JWT access tokens configured via the "JwtSettings" configuration section.</summary>
public sealed class JwtTokenService(IConfiguration configuration) : ITokenService
{
    public string GenerateToken(User user)
    {
        IConfigurationSection jwtSettings = configuration.GetSection("JwtSettings");
        string? secret = jwtSettings["Secret"]
            ?? throw new InvalidOperationException("JWT Secret is not configured (JwtSettings:Secret).");

        if (Encoding.UTF8.GetByteCount(secret) < 32)
            throw new InvalidOperationException("JwtSettings:Secret must be at least 256 bits (32 bytes) long.");

        Claim[] claims =
        [
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.Role, user.Role.ToString())
        ];

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTimeOffset.UtcNow
                .AddMinutes(double.Parse(jwtSettings["TokenLifetimeMinutes"] ?? "60"))
                .UtcDateTime,
            Issuer = jwtSettings["Issuer"],
            Audience = jwtSettings["Audience"],
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
    }
}
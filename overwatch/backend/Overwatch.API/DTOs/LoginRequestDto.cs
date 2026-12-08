using System.ComponentModel.DataAnnotations;

namespace Overwatch.API.DTOs;

/// <summary>Login credentials supplied by the client.</summary>
public class LoginRequestDto
{
    /// <summary>The email address of the account.</summary>
    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    /// <summary>The plain-text password.</summary>
    [Required]
    public string Password { get; init; } = string.Empty;
}
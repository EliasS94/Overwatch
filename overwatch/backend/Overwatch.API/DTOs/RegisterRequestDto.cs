using System.ComponentModel.DataAnnotations;

namespace Overwatch.API.DTOs;

/// <summary>Registration details supplied by the client.</summary>
public class RegisterRequestDto
{
    /// <summary>The email address of the account.</summary>
    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    /// <summary>The plain-text password (minimum 8 characters).</summary>
    [Required]
    public string Password { get; init; } = string.Empty;
}
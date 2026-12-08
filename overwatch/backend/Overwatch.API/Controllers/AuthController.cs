using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Overwatch.API.DTOs;
using Overwatch.Application.Users;
using Overwatch.Domain.Exceptions;

namespace Overwatch.API.Controllers;

/// <summary>Authentication endpoints: user registration and JWT login.</summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    /// <summary>Initializes a new instance of <see cref="AuthController"/>.</summary>
    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>Verifies credentials and returns a JWT access token.</summary>
    [HttpPost("login")]
    [EnableRateLimiting("AuthLimiter")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        AuthResult? result = await _authService.LoginAsync(request.Email, request.Password, cancellationToken);
        if (result is null)
            return Unauthorized(new { message = "Invalid email or password." });

        _logger.LogInformation("User {Email} logged in.", result.Email);
        return Ok(new
        {
            token = result.Token,
            id = result.Id,
            email = result.Email,
            role = result.Role.ToString(),
            message = "Login successful"
        });
    }

    /// <summary>Registers a new user with the standard User role.</summary>
    [HttpPost("register")]
    [EnableRateLimiting("AuthLimiter")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            Domain.Users.User user = await _authService.RegisterAsync(request.Email, request.Password, cancellationToken);
            _logger.LogInformation("Registered new user {Email}.", user.Email);
            return CreatedAtAction(nameof(Login), new { }, new
            {
                id = user.Id,
                email = user.Email,
                role = user.Role.ToString(),
                message = "User registered successfully."
            });
        }
        catch (UserAlreadyExistsException)
        {
            return Conflict(new { message = "A user with this email already exists." });
        }
    }
}
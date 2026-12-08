using Overwatch.Domain.Enums;

namespace Overwatch.Application.Users;

/// <summary>Outcome of a successful authentication: identity info plus an access token.</summary>
public sealed record AuthResult(Guid Id, string Email, UserRoles Role, string Token);
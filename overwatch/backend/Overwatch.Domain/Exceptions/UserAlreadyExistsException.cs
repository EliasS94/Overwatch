namespace Overwatch.Domain.Exceptions;

/// <summary>Thrown when attempting to register an email that is already taken.</summary>
public class UserAlreadyExistsException(string email) : Exception($"A user with email '{email}' already exists.")
{
    public string Email { get; } = email;
}
using System.ComponentModel.DataAnnotations;

namespace GitHubExplorer.Api.Models;

/// <summary>Credentials sent by the login form; validated by data annotations.</summary>
public class LoginRequest
{
    [Required]
    [StringLength(100)]
    public required string Username { get; set; }

    [Required]
    [StringLength(256)]
    public required string Password { get; set; }
}

/// <summary>A demo user after successful authentication; the ID becomes the JWT subject.</summary>
public record AuthenticatedUser(string Id, string Username);

/// <summary>Login result: the JWT the client stores and sends as a bearer token, plus the user.</summary>
public record LoginResponse(string Token, AuthenticatedUser User);

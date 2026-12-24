using System.ComponentModel.DataAnnotations;

namespace GitHubExplorer.Api.Models;

public class LoginRequest
{
    [Required]
    [StringLength(100)]
    public required string Username { get; set; }

    [Required]
    [StringLength(256)]
    public required string Password { get; set; }
}

public record AuthenticatedUser(string Id, string Username);

public record LoginResponse(string Token, AuthenticatedUser User);

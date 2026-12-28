using GitHubExplorer.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace GitHubExplorer.Api.Services;

/// <summary>
/// Predefined demo users for the assignment (no registration or database).
/// Only salted password hashes are stored, never plaintext passwords.
/// </summary>
public class DemoUserService
{
    private const string ChaimHash = "AQAAAAIACSfAAAAAECYJ/oO8jNf4bxYwp7VCy/+AqUZdZQkiyVOxtEP7ZPWP8vWTO7WiB4XmoVlckqFlFA==";

    private static readonly Dictionary<string, DemoUser> Users = new(StringComparer.OrdinalIgnoreCase)
    {
        ["chaim"] = new("user-1", "chaim", ChaimHash),
        ["tamir"] = new("user-2", "tamir", "AQAAAAIACSfAAAAAEFI2/aH9TgN4B/fTyD8Znz+Fonir0ZWrrjLb2MFDOf80xvAJwBhfquFR9vD0hYg4Sw=="),
        ["guest"] = new("user-3", "guest", "AQAAAAIACSfAAAAAEBvTybbuBbK+z8mE4kazALw1Rf4hgtiPjI2hBJ6FUDjsY2Arjw7/errJzVM+ObEMCg==")
    };

    private readonly PasswordHasher<string> _passwordHasher = new();

    /// <summary>Returns the user when the password matches its stored hash, otherwise null.</summary>
    public AuthenticatedUser? Authenticate(string username, string password)
    {
        Users.TryGetValue(username, out var user);
        // Verify a hash even for unknown users to avoid an obvious timing difference.
        var result = _passwordHasher.VerifyHashedPassword(username, user?.PasswordHash ?? ChaimHash, password);

        return user is not null && result != PasswordVerificationResult.Failed
            ? new AuthenticatedUser(user.Id, user.Username)
            : null;
    }

    private sealed record DemoUser(string Id, string Username, string PasswordHash);
}

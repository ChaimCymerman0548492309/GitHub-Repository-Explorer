using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GitHubExplorer.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace GitHubExplorer.Api.Services;

/// <summary>
/// Issues the JWTs validated by the bearer authentication configured in Program.cs.
/// The token carries the user ID as its subject, which later keys the bookmark session.
/// </summary>
public class JwtService(string issuer, string audience, string signingKey, int expirationMinutes)
{
    private readonly SigningCredentials credentials = new(
        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
        SecurityAlgorithms.HmacSha256);

    /// <summary>Creates a signed (HMAC-SHA256), expiring token for an authenticated demo user.</summary>
    public string CreateToken(AuthenticatedUser user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

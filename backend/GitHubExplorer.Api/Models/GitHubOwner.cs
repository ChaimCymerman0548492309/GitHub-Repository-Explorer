using System.Text.Json;
using System.Text.Json.Serialization;

namespace GitHubExplorer.Api.Models;

/// <summary>
/// Repository owner; the UI shows the login and avatar, and extension data preserves
/// every other field GitHub returned.
/// </summary>
public class GitHubOwner
{
    [JsonPropertyName("login")]
    public required string Login { get; set; }

    [JsonPropertyName("avatar_url")]
    public required string AvatarUrl { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalProperties { get; set; } = new();
}

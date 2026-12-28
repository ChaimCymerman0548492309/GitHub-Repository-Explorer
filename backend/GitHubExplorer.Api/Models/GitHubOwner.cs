using System.Text.Json;
using System.Text.Json.Serialization;

namespace GitHubExplorer.Api.Models;

public class GitHubOwner
{
    [JsonPropertyName("login")]
    public required string Login { get; set; }

    [JsonPropertyName("avatar_url")]
    public required string AvatarUrl { get; set; }

    // Keep unmodeled owner fields when a repository is bookmarked.
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalProperties { get; set; } = new();
}

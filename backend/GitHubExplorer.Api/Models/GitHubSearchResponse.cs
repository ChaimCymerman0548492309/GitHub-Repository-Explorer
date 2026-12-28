using System.Text.Json;
using System.Text.Json.Serialization;

namespace GitHubExplorer.Api.Models;

/// <summary>GitHub search envelope; extension data preserves any extra top-level fields.</summary>
public class GitHubSearchResponse
{
    [JsonPropertyName("total_count")]
    public required long TotalCount { get; set; }

    [JsonPropertyName("incomplete_results")]
    public required bool IncompleteResults { get; set; }

    [JsonPropertyName("items")]
    public required List<GitHubRepository> Items { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalProperties { get; set; } = new();
}

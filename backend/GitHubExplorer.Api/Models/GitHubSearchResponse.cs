using System.Text.Json;
using System.Text.Json.Serialization;

namespace GitHubExplorer.Api.Models;

public class GitHubSearchResponse
{
    [JsonPropertyName("total_count")]
    public required long TotalCount { get; set; }

    [JsonPropertyName("incomplete_results")]
    public required bool IncompleteResults { get; set; }

    [JsonPropertyName("items")]
    public required List<GitHubRepository> Items { get; set; }

    // Preserve other fields returned by GitHub alongside the typed search results.
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalProperties { get; set; } = new();
}

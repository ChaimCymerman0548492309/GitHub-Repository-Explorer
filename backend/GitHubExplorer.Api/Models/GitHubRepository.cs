using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GitHubExplorer.Api.Models;

/// <summary>
/// A GitHub repository as returned by the search API. Fields the UI does not display
/// are kept in <see cref="AdditionalProperties"/> via JSON extension data, so a bookmark
/// stores the complete original object rather than only the displayed subset.
/// </summary>
public class GitHubRepository
{
    [JsonPropertyName("id")]
    [Range(typeof(long), "1", "9223372036854775807")]
    public required long Id { get; set; }

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("full_name")]
    public required string FullName { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("html_url")]
    public required string HtmlUrl { get; set; }

    [JsonPropertyName("stargazers_count")]
    public required long StargazersCount { get; set; }

    [JsonPropertyName("language")]
    public string? Language { get; set; }

    [JsonPropertyName("owner")]
    public required GitHubOwner Owner { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalProperties { get; set; } = new();
}

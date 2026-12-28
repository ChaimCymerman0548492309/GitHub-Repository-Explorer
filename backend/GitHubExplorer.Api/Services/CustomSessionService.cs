using System.Collections.Concurrent;
using System.Security.Claims;
using System.Text.Json;
using GitHubExplorer.Api.Models;

namespace GitHubExplorer.Api.Services;

public class CustomSessionService
{
    // Each authenticated user has an independent, in-memory set keyed by GitHub repository ID.
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<long, GitHubRepository>> bookmarks = new();

    public bool AddBookmark(ClaimsPrincipal user, GitHubRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        var userId = GetUserId(user);
        var copy = Copy(repository);
        var userBookmarks = bookmarks.GetOrAdd(userId, _ => new ConcurrentDictionary<long, GitHubRepository>());
        return userBookmarks.TryAdd(copy.Id, copy);
    }

    public IReadOnlyList<GitHubRepository> GetBookmarks(ClaimsPrincipal user)
    {
        var userId = GetUserId(user);
        return bookmarks.TryGetValue(userId, out var userBookmarks)
            ? userBookmarks.Values.Select(Copy).ToArray()
            : Array.Empty<GitHubRepository>();
    }

    public bool RemoveBookmark(ClaimsPrincipal user, long repositoryId)
    {
        var userId = GetUserId(user);
        return bookmarks.TryGetValue(userId, out var userBookmarks) &&
            userBookmarks.TryRemove(repositoryId, out _);
    }

    private static string GetUserId(ClaimsPrincipal user)
    {
        ArgumentNullException.ThrowIfNull(user);
        var userId = user.Identities
            .Where(identity => identity.IsAuthenticated)
            .Select(identity => identity.FindFirst(ClaimTypes.NameIdentifier)?.Value)
            .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));

        return userId ?? throw new UnauthorizedAccessException("An authenticated user ID is required.");
    }

    private static GitHubRepository Copy(GitHubRepository repository)
    {
        // Clone both modeled properties and extension data.
        var json = JsonSerializer.SerializeToUtf8Bytes(repository);
        return JsonSerializer.Deserialize<GitHubRepository>(json)
            ?? throw new InvalidOperationException("Could not copy the repository.");
    }
}

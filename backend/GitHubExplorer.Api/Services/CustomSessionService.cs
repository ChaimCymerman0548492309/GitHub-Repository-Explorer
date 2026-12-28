using System.Collections.Concurrent;
using System.Security.Claims;
using System.Text.Json;
using GitHubExplorer.Api.Models;

namespace GitHubExplorer.Api.Services;

/// <summary>
/// Custom in-memory session storage for bookmarks, as required by the assignment:
/// no database, Redis, or ASP.NET Core Session. Bookmarks are keyed by the user ID
/// from the validated JWT claims and then by GitHub repository ID, and the complete
/// repository object is preserved. Data lives only while the backend process runs.
/// </summary>
public class CustomSessionService
{
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<long, GitHubRepository>> bookmarks = new();

    /// <summary>Adds a bookmark for the user; returns false when it already exists (no duplicates).</summary>
    public bool AddBookmark(ClaimsPrincipal user, GitHubRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        var userId = GetUserId(user);
        var copy = Copy(repository);
        var userBookmarks = bookmarks.GetOrAdd(userId, _ => new ConcurrentDictionary<long, GitHubRepository>());
        return userBookmarks.TryAdd(copy.Id, copy);
    }

    /// <summary>Returns copies of the user's bookmarks, so callers cannot mutate stored state.</summary>
    public IReadOnlyList<GitHubRepository> GetBookmarks(ClaimsPrincipal user)
    {
        var userId = GetUserId(user);
        return bookmarks.TryGetValue(userId, out var userBookmarks)
            ? userBookmarks.Values.Select(Copy).ToArray()
            : Array.Empty<GitHubRepository>();
    }

    /// <summary>Removes a bookmark; returns false when the user has no such bookmark.</summary>
    public bool RemoveBookmark(ClaimsPrincipal user, long repositoryId)
    {
        var userId = GetUserId(user);
        return bookmarks.TryGetValue(userId, out var userBookmarks) &&
            userBookmarks.TryRemove(repositoryId, out _);
    }

    // The session key is the authenticated user ID claim, never a client-supplied value.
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

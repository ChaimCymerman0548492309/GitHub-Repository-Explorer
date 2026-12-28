using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using GitHubExplorer.Api.Models;

namespace GitHubExplorer.Api.Services;

/// <summary>
/// Server-side GitHub repository search. Calling GitHub from the backend keeps the
/// browser away from the upstream API and lets us translate rate limits, timeouts
/// and invalid responses into clear API errors for the client.
/// </summary>
public class GitHubService(HttpClient client, ILogger<GitHubService> logger)
{
    /// <summary>Searches repositories by keyword, preserving GitHub's complete JSON objects.</summary>
    public async Task<GitHubSearchResponse> SearchAsync(string keyword, CancellationToken cancellationToken)
    {
        try
        {
            var query = Uri.EscapeDataString(keyword);
            using var response = await client.GetAsync($"search/repositories?q={query}", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("GitHub repository search returned HTTP {StatusCode}.", (int)response.StatusCode);

                if (response.StatusCode == HttpStatusCode.TooManyRequests ||
                    (response.StatusCode == HttpStatusCode.Forbidden &&
                     (response.Headers.RetryAfter is not null ||
                      response.Headers.TryGetValues("X-RateLimit-Remaining", out var remaining) &&
                      remaining.Contains("0"))))
                {
                    throw new GitHubSearchException(
                        StatusCodes.Status429TooManyRequests,
                        "GitHub's rate limit has been reached. Please try again later.");
                }

                if (response.StatusCode == HttpStatusCode.UnprocessableEntity)
                {
                    throw new GitHubSearchException(
                        StatusCodes.Status400BadRequest,
                        "GitHub could not process this search query. Check the search terms and try again.");
                }

                throw new GitHubSearchException(
                    StatusCodes.Status502BadGateway,
                    "GitHub repository search is currently unavailable. Please try again later.");
            }

            var result = await response.Content.ReadFromJsonAsync<GitHubSearchResponse>(cancellationToken);
            if (result?.Items is null)
            {
                logger.LogWarning("GitHub returned an empty or invalid repository search response.");
                throw new GitHubSearchException(
                    StatusCodes.Status502BadGateway,
                    "GitHub returned an invalid search response.");
            }

            return result;
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(ex, "GitHub repository search timed out.");
            throw new GitHubSearchException(
                StatusCodes.Status504GatewayTimeout,
                "GitHub repository search timed out. Please try again.");
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "GitHub repository search failed due to a network error.");
            throw new GitHubSearchException(
                StatusCodes.Status502BadGateway,
                "Could not connect to GitHub. Please try again later.");
        }
        catch (JsonException ex)
        {
            logger.LogWarning(ex, "GitHub returned an invalid repository search response.");
            throw new GitHubSearchException(
                StatusCodes.Status502BadGateway,
                "GitHub returned an invalid search response.");
        }
    }
}

/// <summary>An upstream GitHub failure already mapped to the HTTP status returned to the client.</summary>
public sealed class GitHubSearchException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

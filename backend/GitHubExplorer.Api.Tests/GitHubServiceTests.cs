using System.Net;
using System.Text;
using System.Text.Json;
using GitHubExplorer.Api.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace GitHubExplorer.Api.Tests;

public class GitHubServiceTests
{
    [Fact]
    public async Task Search_EncodesQueryAndPreservesRepositoryAndOwnerFields()
    {
        const string json = """
            {
              "total_count": 1,
              "incomplete_results": false,
              "items": [{
                "id": 4294967296,
                "name": "example",
                "full_name": "owner/example",
                "description": null,
                "html_url": "https://github.com/owner/example",
                "stargazers_count": 3,
                "language": "C#",
                "owner": {
                  "login": "owner",
                  "avatar_url": "https://example.test/avatar",
                  "id": 123,
                  "extra": { "nested": true }
                },
                "topics": ["dotnet", "test"],
                "license": { "key": "mit" }
              }],
              "extra_metadata": true
            }
            """;

        Uri? requestedUri = null;
        var service = CreateService((request, _) =>
        {
            requestedUri = request.RequestUri;
            return Task.FromResult(JsonResponse(json));
        });

        var result = await service.SearchAsync("angular & c#", CancellationToken.None);

        Assert.Equal("?q=angular%20%26%20c%23", requestedUri!.Query);
        Assert.Equal(4294967296L, result.Items[0].Id);
        using var original = JsonDocument.Parse(json);
        var serialized = JsonSerializer.SerializeToElement(result);
        Assert.True(JsonElement.DeepEquals(
            original.RootElement.GetProperty("items")[0],
            serialized.GetProperty("items")[0]));
        Assert.True(serialized.GetProperty("extra_metadata").GetBoolean());
    }

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests, false, 429)]
    [InlineData(HttpStatusCode.Forbidden, true, 429)]
    [InlineData(HttpStatusCode.UnprocessableEntity, false, 400)]
    [InlineData(HttpStatusCode.InternalServerError, false, 502)]
    [InlineData(HttpStatusCode.Forbidden, false, 502)]
    public async Task Search_MapsGitHubErrors(HttpStatusCode upstream, bool exhausted, int expected)
    {
        var service = CreateService((_, _) =>
        {
            var response = new HttpResponseMessage(upstream);
            if (exhausted)
            {
                response.Headers.Add("X-RateLimit-Remaining", "0");
            }
            return Task.FromResult(response);
        });

        var error = await Assert.ThrowsAsync<GitHubSearchException>(
            () => service.SearchAsync("angular", CancellationToken.None));

        Assert.Equal(expected, error.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(error.Message));
    }

    [Fact]
    public async Task Search_MapsSecondaryRateLimit()
    {
        var service = CreateService((_, _) =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.Forbidden);
            response.Headers.RetryAfter = new System.Net.Http.Headers.RetryConditionHeaderValue(TimeSpan.FromSeconds(60));
            return Task.FromResult(response);
        });

        var error = await Assert.ThrowsAsync<GitHubSearchException>(
            () => service.SearchAsync("angular", CancellationToken.None));

        Assert.Equal(429, error.StatusCode);
    }

    [Fact]
    public async Task Search_MapsNetworkFailures()
    {
        var service = CreateService((_, _) => throw new HttpRequestException("network failure"));

        var error = await Assert.ThrowsAsync<GitHubSearchException>(
            () => service.SearchAsync("angular", CancellationToken.None));

        Assert.Equal(502, error.StatusCode);
        Assert.DoesNotContain("network failure", error.Message);
    }

    [Theory]
    [InlineData("{ invalid")]
    [InlineData("null")]
    [InlineData("{\"total_count\":0,\"incomplete_results\":false,\"items\":null}")]
    public async Task Search_MapsInvalidJson(string json)
    {
        var service = CreateService((_, _) => Task.FromResult(JsonResponse(json)));

        var error = await Assert.ThrowsAsync<GitHubSearchException>(
            () => service.SearchAsync("angular", CancellationToken.None));

        Assert.Equal(502, error.StatusCode);
    }

    [Fact]
    public async Task Search_MapsTimeout()
    {
        var service = CreateService(async (_, cancellationToken) =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            return JsonResponse("{}");
        }, TimeSpan.FromMilliseconds(50));

        var error = await Assert.ThrowsAsync<GitHubSearchException>(
            () => service.SearchAsync("angular", CancellationToken.None));

        Assert.Equal(504, error.StatusCode);
    }

    [Fact]
    public async Task Search_PreservesCallerCancellation()
    {
        var service = CreateService(async (_, cancellationToken) =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            return JsonResponse("{}");
        });
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.SearchAsync("angular", cancellation.Token));
    }

    private static GitHubService CreateService(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send,
        TimeSpan? timeout = null)
    {
        var client = new HttpClient(new StubHandler(send))
        {
            BaseAddress = new Uri("https://api.github.com/"),
            Timeout = timeout ?? TimeSpan.FromSeconds(5)
        };
        return new GitHubService(client, NullLogger<GitHubService>.Instance);
    }

    private static HttpResponseMessage JsonResponse(string json) => new(HttpStatusCode.OK)
    {
        Content = new StringContent(json, Encoding.UTF8, "application/json")
    };

    private sealed class StubHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) => send(request, cancellationToken);
    }
}

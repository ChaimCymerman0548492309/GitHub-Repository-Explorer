using System.Net;
using GitHubExplorer.Api.Controllers;
using GitHubExplorer.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace GitHubExplorer.Api.Tests;

public class RepositoriesControllerTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task Search_RejectsEmptyQueriesWithoutCallingGitHub(string? query)
    {
        using var services = CreateServices();
        using var handler = new StubHandler();
        var controller = CreateController(services, handler);

        var result = await controller.Search(query, CancellationToken.None);

        var response = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(400, response.StatusCode);
        Assert.Equal("Enter a repository search keyword.", Assert.IsType<ProblemDetails>(response.Value).Detail);
        Assert.Equal(0, handler.RequestCount);
    }

    [Fact]
    public async Task Search_ReturnsProblemDetailsForUpstreamRateLimit()
    {
        using var services = CreateServices();
        using var handler = new StubHandler();
        var controller = CreateController(services, handler);

        var result = await controller.Search("angular", CancellationToken.None);

        var response = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(429, response.StatusCode);
        Assert.Equal(429, Assert.IsType<ProblemDetails>(response.Value).Status);
        Assert.Equal(1, handler.RequestCount);
    }

    private static ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddControllers();
        return services.BuildServiceProvider();
    }

    private static RepositoriesController CreateController(IServiceProvider services, HttpMessageHandler handler)
    {
        var client = new HttpClient(handler) { BaseAddress = new Uri("https://api.github.com/") };
        var service = new GitHubService(client, NullLogger<GitHubService>.Instance);
        return new RepositoriesController(service)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { RequestServices = services }
            }
        };
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        public int RequestCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestCount++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.TooManyRequests));
        }
    }
}

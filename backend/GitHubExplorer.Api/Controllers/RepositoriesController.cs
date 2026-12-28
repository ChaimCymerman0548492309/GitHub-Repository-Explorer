using GitHubExplorer.Api.Models;
using GitHubExplorer.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GitHubExplorer.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/repositories")]
public class RepositoriesController(GitHubService gitHubService) : ControllerBase
{
    [HttpGet("search")]
    [ProducesResponseType<GitHubSearchResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status504GatewayTimeout)]
    public async Task<ActionResult<GitHubSearchResponse>> Search(
        [FromQuery] string? q,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid search query",
                detail: "Enter a repository search keyword.");
        }

        try
        {
            return Ok(await gitHubService.SearchAsync(q.Trim(), cancellationToken));
        }
        catch (GitHubSearchException ex)
        {
            // Return the service's safe, actionable error rather than exposing upstream details.
            return Problem(statusCode: ex.StatusCode, title: "Repository search failed", detail: ex.Message);
        }
    }
}

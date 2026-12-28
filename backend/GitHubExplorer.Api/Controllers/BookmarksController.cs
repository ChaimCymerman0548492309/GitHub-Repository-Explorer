using GitHubExplorer.Api.Models;
using GitHubExplorer.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GitHubExplorer.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/bookmarks")]
public class BookmarksController(CustomSessionService session) : ControllerBase
{
    // The session derives the owner from the validated principal, never from request data.
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<GitHubRepository>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IReadOnlyList<GitHubRepository>> Get()
    {
        return Ok(session.GetBookmarks(User));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Add(GitHubRepository repository)
    {
        return session.AddBookmark(User, repository)
            ? StatusCode(StatusCodes.Status201Created)
            : NoContent();
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Remove(long id)
    {
        if (!session.RemoveBookmark(User, id))
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Bookmark not found",
                detail: "The bookmark does not exist.");
        }

        return NoContent();
    }
}

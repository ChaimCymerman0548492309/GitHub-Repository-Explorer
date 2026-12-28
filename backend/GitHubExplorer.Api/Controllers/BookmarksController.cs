using GitHubExplorer.Api.Models;
using GitHubExplorer.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GitHubExplorer.Api.Controllers;

/// <summary>
/// Bookmarks of the authenticated user. The user identity comes only from the validated
/// JWT claims, so a client can never read or change another user's bookmarks.
/// </summary>
[ApiController]
[Authorize]
[Route("api/bookmarks")]
public class BookmarksController(CustomSessionService session) : ControllerBase
{
    /// <summary>Returns the complete repository objects bookmarked by the current user.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<GitHubRepository>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IReadOnlyList<GitHubRepository>> Get()
    {
        return Ok(session.GetBookmarks(User));
    }

    /// <summary>Saves the complete repository object; 201 when added, 204 if already bookmarked.</summary>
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

    /// <summary>Removes one bookmark by GitHub repository ID; 404 when it does not exist.</summary>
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

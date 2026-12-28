using GitHubExplorer.Api.Models;
using GitHubExplorer.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GitHubExplorer.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(DemoUserService users, JwtService jwtService) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public ActionResult<LoginResponse> Login(LoginRequest request)
    {
        var user = users.Authenticate(request.Username.Trim(), request.Password);
        if (user is null)
        {
            return Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Invalid credentials",
                detail: "Invalid username or password.");
        }

        // Issue a token only after the demo password hash has been verified.
        return Ok(new LoginResponse(jwtService.CreateToken(user), user));
    }
}

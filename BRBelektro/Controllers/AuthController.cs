using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication.Cookies;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{

[AllowAnonymous]
[HttpGet("login")]
public IActionResult Login()
{
    var properties = new AuthenticationProperties
    {
        RedirectUri = "/admin",
        IsPersistent = false
    };

    return Challenge(
        properties,
        GoogleDefaults.AuthenticationScheme
    );
}

    [Authorize(Policy = "AdminOnly")]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            Id = User.FindFirstValue(ClaimTypes.NameIdentifier),
            Email = User.FindFirstValue(ClaimTypes.Email)
        });
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpGet("csrf")]
    public IActionResult GetCsrfToken(
        [FromServices] IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);

        return Ok(new
        {
            token = tokens.RequestToken
        });
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        return NoContent();
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpGet("/admin")]
    public IActionResult Dashboard(
        [FromServices] IWebHostEnvironment environment)
    {
        var path = Path.Combine(
            environment.ContentRootPath,
            "Protected",
            "index2.html"
        );

        Response.Headers["Cache-Control"] = "no-store";

        return PhysicalFile(path, "text/html");
    }
}
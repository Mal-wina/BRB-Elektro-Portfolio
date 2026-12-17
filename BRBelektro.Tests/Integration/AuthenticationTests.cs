using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BRBelektro.Tests.Integration;

public class AuthenticationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthenticationTests(
        CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                BaseAddress = new Uri("https://localhost")
            });
    }

    [Fact]
    public async Task Admin_WithoutLogin_ShouldRedirect()
    {
        var response = await _client.GetAsync("/admin");

        Assert.Equal(
            HttpStatusCode.Redirect,
            response.StatusCode
        );

        Assert.Contains(
            "/login.html",
            response.Headers.Location?.ToString() ?? ""
        );
    }

    [Fact]
    public async Task Me_WithoutLogin_ShouldReturn401()
    {
        var response = await _client.GetAsync("/api/auth/me");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode
        );
    }

    [Fact]
    public async Task Csrf_WithoutLogin_ShouldReturn401()
    {
        var response = await _client.GetAsync("/api/auth/csrf");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode
        );
    }

    [Fact]
    public async Task Logout_WithoutLogin_ShouldReturn401()
    {
        var response = await _client.PostAsync(
            "/api/auth/logout",
            null
        );

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode
        );
    }

    [Fact]
    public async Task LoginPage_ShouldBePubliclyAccessible()
    {
        var response = await _client.GetAsync("/login.html");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );
    }
}
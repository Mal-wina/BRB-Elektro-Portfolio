using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BRBelektro.Tests.Integration;

public class CsrfTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public CsrfTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private HttpClient CreateAdminClient()
    {
        var client = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = "Test";
                    options.DefaultChallengeScheme = "Test";
                    options.DefaultForbidScheme = "Test";
                })
                .AddScheme<
                    AuthenticationSchemeOptions,
                    TestAuthHandler>("Test", options => { });
            });
        })
        .CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true,
            BaseAddress = new Uri("https://localhost")
        });

        client.DefaultRequestHeaders.Add(
            "X-Test-User", "test-admin-id"
        );

        return client;
    }

    [Fact]
    public async Task CsrfEndpoint_Admin_ShouldReturnToken()
    {
        using var client = CreateAdminClient();

        var response = await client.GetAsync("/api/auth/csrf");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<CsrfResponse>();

        Assert.NotNull(result);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
    }

    [Fact]
    public async Task Logout_WithoutCsrfToken_ShouldReturn400()
    {
        using var client = CreateAdminClient();

        var response = await client.PostAsync(
            "/api/auth/logout", null
        );

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }

    [Fact]
    public async Task Logout_WithInvalidCsrfToken_ShouldReturn400()
    {
        using var client = CreateAdminClient();

        var tokenResponse = await client.GetAsync("/api/auth/csrf");
        tokenResponse.EnsureSuccessStatusCode();

        client.DefaultRequestHeaders.Add(
            "X-CSRF-TOKEN", "invalid-token"
        );

        var response = await client.PostAsync(
            "/api/auth/logout", null
        );

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }

    [Fact]
    public async Task Logout_WithValidCsrfToken_ShouldReturn204()
    {
        using var client = CreateAdminClient();

        var tokenResponse = await client.GetAsync("/api/auth/csrf");
        tokenResponse.EnsureSuccessStatusCode();

        var result = await tokenResponse.Content
            .ReadFromJsonAsync<CsrfResponse>();

        Assert.NotNull(result);

        client.DefaultRequestHeaders.Add(
            "X-CSRF-TOKEN", result.Token
        );

        var response = await client.PostAsync(
            "/api/auth/logout", null
        );

        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode
        );
    }

    private record CsrfResponse(string Token);
}
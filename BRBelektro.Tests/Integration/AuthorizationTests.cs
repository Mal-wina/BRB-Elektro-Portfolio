using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BRBelektro.Tests.Integration;

public class AuthorizationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AuthorizationTests(
        CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private HttpClient CreateClient(string? userId = null)
    {
        var client = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.AddAuthentication(options =>
                {
                    options.DefaultScheme = "Test";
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
            BaseAddress = new Uri("https://localhost")
        });

        if (userId != null)
        {
            client.DefaultRequestHeaders.Add(
                "X-Test-User", userId
            );
        }

        return client;
    }

    [Fact]
    public async Task Me_AnonymousUser_ShouldReturn401()
    {
        using var client = CreateClient();

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode
        );
    }

    [Fact]
    public async Task Me_NonAdminUser_ShouldReturn403()
    {
        using var client = CreateClient("unauthorized-user");

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode
        );
    }

    [Fact]
    public async Task Me_AdminUser_ShouldReturn200()
    {
        using var client = CreateClient("test-admin-id");

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );
    }

    [Fact]
    public async Task Admin_NonAdminUser_ShouldReturn403()
    {
        using var client = CreateClient("unauthorized-user");

        var response = await client.GetAsync("/admin");

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode
        );
    }

    [Fact]
    public async Task Admin_AdminUser_ShouldReturn200()
    {
        using var client = CreateClient("test-admin-id");

        var response = await client.GetAsync("/admin");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );
    }
}
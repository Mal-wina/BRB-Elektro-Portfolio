using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BRBelektro.Tests.Integration;

public class SecurityHeadersTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public SecurityHeadersTests(
        CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                BaseAddress = new Uri("https://localhost")
            });
    }

    [Theory]
    [InlineData("X-Content-Type-Options", "nosniff")]
    [InlineData("X-Frame-Options", "DENY")]
    [InlineData("Referrer-Policy", "strict-origin-when-cross-origin")]
    public async Task SecurityHeaders_ShouldBePresent(
        string header,
        string expectedValue)
    {
        var response = await _client.GetAsync("/login.html");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.True(
            response.Headers.TryGetValues(header, out var values),
            $"Missing security header: {header}"
        );

        Assert.Contains(expectedValue, values!);
    }

    [Fact]
    public async Task ContentSecurityPolicy_ShouldBePresent()
    {
        var response = await _client.GetAsync("/login.html");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.True(
            response.Headers.TryGetValues(
                "Content-Security-Policy",
                out var values
            )
        );

        var policy = string.Join("; ", values!);

        Assert.Contains("default-src 'self'", policy);
        Assert.Contains("script-src 'self'", policy);
        Assert.Contains("object-src 'none'", policy);
        Assert.Contains("frame-ancestors 'none'", policy);
        Assert.Contains("base-uri 'self'", policy);
        Assert.Contains("form-action 'self'", policy);

        Assert.DoesNotContain("'unsafe-inline'", policy);
        Assert.DoesNotContain("'unsafe-eval'", policy);
    }

    [Fact]
    public async Task PermissionsPolicy_ShouldRestrictFeatures()
    {
        var response = await _client.GetAsync("/login.html");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.True(
            response.Headers.TryGetValues(
                "Permissions-Policy",
                out var values
            )
        );

        var policy = string.Join(", ", values!);

        Assert.Contains("camera=()", policy);
        Assert.Contains("microphone=()", policy);
        Assert.Contains("geolocation=()", policy);
    }

    [Fact]
    public async Task Hsts_ShouldBeEnabled()
    {
        var response = await _client.GetAsync(
            "https://example.test/login.html"
        );

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.True(
            response.Headers.Contains(
                "Strict-Transport-Security"
            )
        );
    }

    [Fact]
    public async Task ServerHeader_ShouldNotBePresent()
    {
        var response = await _client.GetAsync("/login.html");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.False(response.Headers.Contains("Server"));
    }

    [Fact]
    public async Task SensitiveEndpoint_ShouldNotBeCached()
    {
        var response = await _client.GetAsync("/api/auth/me");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode
        );

        Assert.NotNull(response.Headers.CacheControl);
        Assert.True(response.Headers.CacheControl!.NoStore);
    }
}
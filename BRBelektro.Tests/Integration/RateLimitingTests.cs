using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BRBelektro.Tests.Integration;

public class RateLimitingTests
{
    [Fact]
    public async Task ContactForm_TooManyRequests_ShouldReturn429()
    {
        using var factory = new CustomWebApplicationFactory();

        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                BaseAddress = new Uri("https://localhost")
            });

        var invalidRequest = new
        {
            Name = "",
            Email = "invalid-email",
            PhoneNumber = 0,
            Message = ""
        };

        // first five requests reach model validation
        for (int i = 0; i < 5; i++)
        {
            var response = await client.PostAsJsonAsync(
                "/api/contact",
                invalidRequest
            );

            Assert.Equal(
                HttpStatusCode.BadRequest,
                response.StatusCode
            );
        }

        // sixth request exceeds the rate limit
        var blockedResponse = await client.PostAsJsonAsync(
            "/api/contact",
            invalidRequest
        );

        Assert.Equal(
            HttpStatusCode.TooManyRequests,
            blockedResponse.StatusCode
        );
    }
}
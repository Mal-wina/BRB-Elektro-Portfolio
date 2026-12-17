using System.Net;
using System.Net.Http.Json;
using BRBelektro.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BRBelektro.Tests.Integration;

public class InquiryApiTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public InquiryApiTests(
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

        if (userId != null)
        {
            client.DefaultRequestHeaders.Add(
                "X-Test-User", userId
            );
        }

        return client;
    }

    private InquiryRequestDto CreateInquiry()
    {
        return new InquiryRequestDto
        {
            Name = "Test Customer",
            Epost = "test@example.com",
            Telefon = 91234567,
            Dato = new DateOnly(2026, 12, 6),
            Status = "Ny",
            Betaling = false,
            Beskrivelse = "Integration test"
        };
    }

    private async Task AddCsrfToken(HttpClient client)
    {
        var response = await client.GetAsync("/api/auth/csrf");

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<CsrfResponse>();

        Assert.NotNull(result);

        client.DefaultRequestHeaders.Add(
            "X-CSRF-TOKEN", result.Token
        );
    }

    // Anonymous users cannot read customer data
    [Fact]
    public async Task Get_Anonymous_ShouldReturn401()
    {
        using var client = CreateClient();

        var response = await client.GetAsync("/api/inquiry");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode
        );
    }

    // Authenticated non-admin users cannot read customer data
    [Fact]
    public async Task Get_NonAdmin_ShouldReturn403()
    {
        using var client = CreateClient("unauthorized-user");

        var response = await client.GetAsync("/api/inquiry");

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode
        );
    }

    // Administrators can read customer data
    [Fact]
    public async Task Get_Admin_ShouldReturn200()
    {
        using var client = CreateClient("test-admin-id");

        var response = await client.GetAsync("/api/inquiry");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );
    }

    // Test write permissions for anonymous and non-admin users
    [Theory]
    [InlineData(null, "POST", 401)]
    [InlineData(null, "PUT", 401)]
    [InlineData(null, "DELETE", 401)]
    [InlineData("unauthorized-user", "POST", 403)]
    [InlineData("unauthorized-user", "PUT", 403)]
    [InlineData("unauthorized-user", "DELETE", 403)]
    public async Task Write_WithoutPermission_ShouldBeRejected(
        string? userId,
        string method,
        int expectedStatus)
    {
        using var client = CreateClient(userId);

        var url = method == "POST"
            ? "/api/inquiry"
            : "/api/inquiry/1";

        using var request = new HttpRequestMessage(
            new HttpMethod(method), url
        );

        if (method != "DELETE")
        {
            request.Content = JsonContent.Create(CreateInquiry());
        }

        var response = await client.SendAsync(request);

        Assert.Equal(
            expectedStatus,
            (int)response.StatusCode
        );
    }

    // Even administrators need CSRF protection
    [Theory]
    [InlineData("POST")]
    [InlineData("PUT")]
    [InlineData("DELETE")]
    public async Task Write_WithoutCsrfToken_ShouldReturn400(
        string method)
    {
        using var client = CreateClient("test-admin-id");

        var url = method == "POST"
            ? "/api/inquiry"
            : "/api/inquiry/1";

        using var request = new HttpRequestMessage(
            new HttpMethod(method), url
        );

        if (method != "DELETE")
        {
            request.Content = JsonContent.Create(CreateInquiry());
        }

        var response = await client.SendAsync(request);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }

    // Server-side validation is enforced through HTTP
    [Fact]
    public async Task Create_InvalidInquiry_ShouldReturn400()
    {
        using var client = CreateClient("test-admin-id");

        await AddCsrfToken(client);

        var inquiry = CreateInquiry();
        inquiry.Epost = "invalid-email";

        var response = await client.PostAsJsonAsync(
            "/api/inquiry", inquiry
        );

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode
        );
    }

    // Complete CRUD workflow
    [Fact]
    public async Task Admin_ShouldCompleteCrudWorkflow()
    {
        using var client = CreateClient("test-admin-id");

        await AddCsrfToken(client);

        var inquiry = CreateInquiry();

        // CREATE
        var createResponse = await client.PostAsJsonAsync(
            "/api/inquiry", inquiry
        );

        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode
        );

        var created = await createResponse.Content
            .ReadFromJsonAsync<InquiryResponse>();

        Assert.NotNull(created);
        Assert.True(created.Id > 0);

        var url = $"/api/inquiry/{created.Id}";

        // READ
        var readResponse = await client.GetAsync(url);

        Assert.Equal(
            HttpStatusCode.OK,
            readResponse.StatusCode
        );

        // UPDATE
        inquiry.Name = "Updated Customer";
        inquiry.Status = "Fullført";

        var updateResponse = await client.PutAsJsonAsync(
            url, inquiry
        );

        Assert.Equal(
            HttpStatusCode.NoContent,
            updateResponse.StatusCode
        );

        var updated = await client
            .GetFromJsonAsync<InquiryResponse>(url);

        Assert.NotNull(updated);
        Assert.Equal("Updated Customer", updated.Name);
        Assert.Equal("Fullført", updated.Status);

        // DELETE
        var deleteResponse = await client.DeleteAsync(url);

        Assert.Equal(
            HttpStatusCode.NoContent,
            deleteResponse.StatusCode
        );

        // Verify deletion
        var finalResponse = await client.GetAsync(url);

        Assert.Equal(
            HttpStatusCode.NotFound,
            finalResponse.StatusCode
        );
    }

    private record CsrfResponse(string Token);

    private record InquiryResponse(
        int Id,
        string Name,
        string Status
    );
}
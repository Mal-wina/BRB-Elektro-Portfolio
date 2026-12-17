using BRBelektro.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.HttpOverrides;
using System.Net;
using Microsoft.AspNetCore.DataProtection;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;


var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false;
    options.Limits.MaxRequestBodySize = 64 * 1024;
});

builder.Services.AddAuthorization(options =>
{
    var allowedGoogleIds = builder.Configuration
        .GetSection("Authorization:AllowedGoogleIds")
        .Get<string[]>() ?? Array.Empty<string>();

    options.AddPolicy("AdminOnly", policy =>
    {
        policy.RequireAuthenticatedUser();

        policy.RequireAssertion(context =>
        {
            var googleId = context.User
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return googleId != null &&
                allowedGoogleIds.Contains(
                    googleId,
                    StringComparer.Ordinal
                );
        });
    });
});

builder.Services.AddControllersWithViews();

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});

builder.Services.AddScoped<InquiryRepository>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// Health checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>();


    // Persistent data protection keys in production

if (builder.Environment.IsProduction())
{
    var certificateBase64 = builder.Configuration[
        "DataProtection:CertificateBase64"]
        ?? throw new InvalidOperationException(
            "Data Protection certificate is missing.");

    var certificatePassword = builder.Configuration[
        "DataProtection:CertificatePassword"]
        ?? throw new InvalidOperationException(
            "Data Protection certificate password is missing.");

    var certificate = X509CertificateLoader.LoadPkcs12(
        Convert.FromBase64String(certificateBase64),
        certificatePassword,
        X509KeyStorageFlags.EphemeralKeySet
    );

    builder.Services.AddDataProtection()
        .SetApplicationName("BRB-Elektro")
        .PersistKeysToDbContext<AppDbContext>()
        .ProtectKeysWithCertificate(certificate);
}

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;
    })
    .AddCookie(options =>
    {
        options.Cookie.Name = "__Host-BRB.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.Path = "/";

        options.LoginPath = "/login.html";

        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = false;

        options.Events.OnRedirectToLogin = context =>
        {
            if (context.Request.Path.StartsWithSegments("/admin"))
            {
                context.Response.Redirect("/login.html");
            }
            else
            {
                context.Response.StatusCode = 401;
            }

            return Task.CompletedTask;
        };

        options.Events.OnRedirectToAccessDenied = context =>
        {
            if (context.Request.Path.StartsWithSegments("/admin"))
            {
                context.Response.Redirect(
                    "/login.html?error=unauthorized");
            }
            else
            {
                context.Response.StatusCode = 403;
            }

            return Task.CompletedTask;
        };

    })
    .AddGoogle(options =>
    {
        options.ClientId = builder.Configuration[
            "Authentication:Google:ClientId"]!;

        options.ClientSecret = builder.Configuration[
            "Authentication:Google:ClientSecret"]!;

        options.CallbackPath = "/signin-google";

        options.SignInScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;

        options.SaveTokens = false;
    });

builder.Services.AddRateLimiter(options =>
{
 options.RejectionStatusCode = 429;
 
options.AddPolicy("ContactForm", context =>
RateLimitPartition.GetFixedWindowLimiter(
    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown", factory: _ => new FixedWindowRateLimiterOptions
    {
        PermitLimit = 5,
        Window = TimeSpan.FromMinutes(10),
        QueueLimit = 0
    }));
});

// Trusted reverse proxy configuration
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto;

    options.ForwardLimit = 1;

    var trustedProxies = builder.Configuration
        .GetSection("ReverseProxy:KnownProxies")
        .Get<string[]>() ?? Array.Empty<string>();

    foreach (var proxy in trustedProxies)
    {
        options.KnownProxies.Add(IPAddress.Parse(proxy));
    }
});

var app = builder.Build();

var renderEnabled = builder.Configuration
    .GetValue<bool>("ReverseProxy:RenderEnabled");

if (renderEnabled)
{
    app.Use(async (context, next) =>
    {
        context.Request.Scheme = "https";

        // Retrieve the original client IP from Cloudflare
        if (context.Request.Headers.TryGetValue(
                "CF-Connecting-IP", out var clientIp)
            && clientIp.Count == 1
            && IPAddress.TryParse(clientIp[0], out var ip))
        {
            context.Connection.RemoteIpAddress = ip;
        }

        await next();
    });
}
else
{
    app.UseForwardedHeaders();
}


if(!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

if (!renderEnabled)
{
    app.UseHttpsRedirection();
}

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] =
        "nosniff";

    context.Response.Headers["X-Frame-Options"] =
        "DENY";

    context.Response.Headers["Referrer-Policy"] =
        "strict-origin-when-cross-origin";

    context.Response.Headers["Permissions-Policy"] =
        "camera=(), microphone=(), geolocation=()";

    context.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; " +
        "script-src 'self'; " +
        "style-src 'self'; " +
        "img-src 'self' data:; " +
        "font-src 'self'; " +
        "connect-src 'self'; " +
        "object-src 'none'; " +
        "frame-ancestors 'none'; " +
        "base-uri 'self'; " +
        "form-action 'self';";
    

    if (context.Request.Path.StartsWithSegments("/api/inquiry") ||
        context.Request.Path.StartsWithSegments("/api/auth") ||
        context.Request.Path.StartsWithSegments("/admin"))
    {
        context.Response.Headers["Cache-Control"] =
            "no-store, no-cache, must-revalidate";

        context.Response.Headers["Pragma"] = "no-cache";
        context.Response.Headers["Expires"] = "0";
}

    await next();
});

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
}).AllowAnonymous();

app.Map("/error", () => Results.Problem(
    title: "An unexpected error occured.",
    statusCode: 500
)).AllowAnonymous();

// app.MapFallbackToFile("index.html");


app.Run();

public partial class Program { }
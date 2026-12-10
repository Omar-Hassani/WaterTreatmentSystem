using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WaterTreatmentSystem.Authorization;
using WaterTreatmentSystem.Data;

namespace WaterTreatmentSystem.Tests;

/// <summary>
/// يشغّل التطبيق كاملاً في الذاكرة مع قاعدة بيانات InMemory معزولة وبيانات تجريبية.
/// </summary>
public sealed class AppFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@test.local";
    public const string Password = "TestPassword123";
    public const string EngineerEmail = "eng@test.local";
    public const string TechnicianEmail = "tech@test.local";

    private readonly string _dbName = "wts-tests-" + Guid.NewGuid();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=not-used-in-tests");
        builder.UseSetting("SeedAdmin:Email", AdminEmail);
        builder.UseSetting("SeedAdmin:Password", Password);
        builder.UseSetting("Seed:DemoData", "true");
        builder.UseSetting("RateLimiting:LoginPermitPerMinute", "10000");

        builder.ConfigureServices(services =>
        {
            // استبدال SQL Server بقاعدة InMemory
            var efDescriptors = services.Where(d =>
                d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>) ||
                d.ServiceType == typeof(DbContextOptions) ||
                (d.ServiceType.IsGenericType && d.ServiceType.Name.StartsWith("IDbContextOptionsConfiguration"))).ToList();
            foreach (var d in efDescriptors) services.Remove(d);

            services.AddDbContext<ApplicationDbContext>(o => o.UseInMemoryDatabase(_dbName));
        });
    }

    public async Task EnsureUserAsync(string email, string role)
    {
        using var scope = Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        if (await users.FindByEmailAsync(email) != null) return;
        var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await users.CreateAsync(user, Password);
        Assert.True(result.Succeeded, string.Join(", ", result.Errors.Select(e => e.Description)));
        await users.AddToRoleAsync(user, role);
    }

    public async Task<T> WithDbAsync<T>(Func<ApplicationDbContext, Task<T>> action)
    {
        using var scope = Services.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
    }

    public async Task<TestClient> ClientAsync(string? loginAs = null)
    {
        // نستخدم https لأن الكوكيز في غير بيئة التطوير تحمل خاصية Secure
        var http = CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
        var client = new TestClient(http);

        if (loginAs != null)
        {
            if (loginAs == EngineerEmail) await EnsureUserAsync(EngineerEmail, AppRoles.Engineer);
            if (loginAs == TechnicianEmail) await EnsureUserAsync(TechnicianEmail, AppRoles.Technician);
            var res = await client.LoginAsync(loginAs, Password);
            Assert.Equal(HttpStatusCode.Redirect, res.StatusCode);
        }

        return client;
    }
}

public sealed class TestClient
{
    private static readonly Regex TokenRegex = new("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"", RegexOptions.Compiled);

    public HttpClient Http { get; }

    public TestClient(HttpClient http) => Http = http;

    public Task<HttpResponseMessage> GetAsync(string url) => Http.GetAsync(url);

    public async Task<string> GetTokenAsync(string pageUrl)
    {
        var html = await Http.GetStringAsync(pageUrl);
        var match = TokenRegex.Match(html);
        Assert.True(match.Success, $"No antiforgery token on {pageUrl}");
        return match.Groups[1].Value;
    }

    /// <summary>يجلب رمز CSRF من صفحة ثم يرسل النموذج.</summary>
    public async Task<HttpResponseMessage> PostFormAsync(string url, Dictionary<string, string> data, string? tokenFrom = null)
    {
        var token = await GetTokenAsync(tokenFrom ?? url);
        var form = new Dictionary<string, string>(data) { ["__RequestVerificationToken"] = token };
        return await Http.PostAsync(url, new FormUrlEncodedContent(form));
    }

    public Task<HttpResponseMessage> LoginAsync(string email, string password) =>
        PostFormAsync("/Account/Login", new() { ["Email"] = email, ["Password"] = password });
}

public static class ResponseExtensions
{
    public static bool IsRedirectTo(this HttpResponseMessage res, string pathFragment) =>
        res.StatusCode == HttpStatusCode.Redirect &&
        (res.Headers.Location?.OriginalString.Contains(pathFragment, StringComparison.OrdinalIgnoreCase) ?? false);

    public static bool IsAccessDenied(this HttpResponseMessage res) => res.IsRedirectTo("/Account/AccessDenied");
}

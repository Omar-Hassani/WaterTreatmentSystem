using System.Net;
using Microsoft.EntityFrameworkCore;

namespace WaterTreatmentSystem.Tests;

/// <summary>اختبارات أمنية: المصادقة، الصلاحيات، CSRF، Over-posting، التحقق من المدخلات، XSS.</summary>
public class SecurityTests : IClassFixture<AppFactory>
{
    private readonly AppFactory _app;

    public SecurityTests(AppFactory app) => _app = app;

    // ─────────────── المصادقة ───────────────

    [Theory]
    [InlineData("/")]
    [InlineData("/Plants")]
    [InlineData("/Plants/Details/1")]
    [InlineData("/Plants/Create")]
    [InlineData("/Users")]
    [InlineData("/WaterQuality/Create?plantId=1")]
    [InlineData("/Components/Edit/1")]
    public async Task Anonymous_IsRedirectedToLogin(string url)
    {
        var client = await _app.ClientAsync();
        var res = await client.GetAsync(url);
        Assert.True(res.IsRedirectTo("/Account/Login"), $"{url} → {res.StatusCode} {res.Headers.Location}");
    }

    [Fact]
    public async Task PublicRegistration_IsNotAvailable()
    {
        var client = await _app.ClientAsync();
        var res = await client.GetAsync("/Identity/Account/Register");
        Assert.NotEqual(HttpStatusCode.OK, res.StatusCode);
    }

    [Fact]
    public async Task Login_WrongPassword_ShowsGenericError()
    {
        var client = await _app.ClientAsync();
        var res = await client.LoginAsync(AppFactory.AdminEmail, "WrongPassword9");
        var html = await res.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Contains("البريد الإلكتروني أو كلمة المرور غير صحيحة", html);
    }

    [Fact]
    public async Task Login_UnknownUser_ShowsSameGenericError()
    {
        var client = await _app.ClientAsync();
        var html = await (await client.LoginAsync("nobody@test.local", "Whatever123")).Content.ReadAsStringAsync();
        Assert.Contains("البريد الإلكتروني أو كلمة المرور غير صحيحة", html);
    }

    [Theory]
    [InlineData("https://evil.example.com/phish")]
    [InlineData("//evil.example.com")]
    [InlineData("/\\evil.example.com")]
    public async Task Login_ExternalReturnUrl_IsIgnored(string returnUrl)
    {
        var client = await _app.ClientAsync();
        var res = await client.PostFormAsync("/Account/Login", new()
        {
            ["Email"] = AppFactory.AdminEmail,
            ["Password"] = AppFactory.Password,
            ["ReturnUrl"] = returnUrl
        });
        Assert.Equal(HttpStatusCode.Redirect, res.StatusCode);
        Assert.DoesNotContain("evil", res.Headers.Location!.OriginalString);
    }

    [Fact]
    public async Task Account_IsLockedOut_AfterFiveFailedAttempts()
    {
        const string email = "lockout@test.local";
        await _app.EnsureUserAsync(email, Authorization.AppRoles.Technician);
        var client = await _app.ClientAsync();

        for (var i = 0; i < 5; i++)
            await client.LoginAsync(email, "WrongPassword" + i);

        var html = await (await client.LoginAsync(email, AppFactory.Password)).Content.ReadAsStringAsync();
        Assert.Contains("مقفل", html);
    }

    // ─────────────── الترويسات و CSRF ───────────────

    [Fact]
    public async Task SecurityHeaders_ArePresent()
    {
        var client = await _app.ClientAsync();
        var res = await client.GetAsync("/Account/Login");
        Assert.Contains("script-src 'self'", res.Headers.GetValues("Content-Security-Policy").Single());
        Assert.Equal("DENY", res.Headers.GetValues("X-Frame-Options").Single());
        Assert.Equal("nosniff", res.Headers.GetValues("X-Content-Type-Options").Single());
    }

    [Fact]
    public async Task Post_WithoutAntiforgeryToken_IsRejected()
    {
        var client = await _app.ClientAsync(AppFactory.AdminEmail);
        var res = await client.Http.PostAsync("/Plants/Delete/1", new FormUrlEncodedContent(new Dictionary<string, string>()));
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.True(await _app.WithDbAsync(db => db.Plants.AnyAsync(p => p.Id == 1)));
    }

    // ─────────────── الصلاحيات حسب الدور ───────────────

    [Theory]
    [InlineData("/Plants/Create")]
    [InlineData("/Plants/Edit/1")]
    [InlineData("/Plants/Delete/1")]
    [InlineData("/Users")]
    [InlineData("/Components/Create?plantId=1")]
    [InlineData("/WaterQuality/Edit/1")]
    [InlineData("/Maintenance/Edit/1")]
    public async Task Technician_CannotOpenRestrictedPages(string url)
    {
        var client = await _app.ClientAsync(AppFactory.TechnicianEmail);
        Assert.True((await client.GetAsync(url)).IsAccessDenied(), url);
    }

    [Theory]
    [InlineData("/Plants/Details/1")]
    [InlineData("/WaterQuality/Create?plantId=1")]
    [InlineData("/Maintenance/Create?plantId=1")]
    public async Task Technician_CanViewAndAddRecords(string url)
    {
        var client = await _app.ClientAsync(AppFactory.TechnicianEmail);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(url)).StatusCode);
    }

    [Fact]
    public async Task Technician_CannotDeleteAnalysis_ViaDirectPost()
    {
        var client = await _app.ClientAsync(AppFactory.TechnicianEmail);
        var res = await client.PostFormAsync("/WaterQuality/Delete/1", new(), tokenFrom: "/Plants/Details/1");
        Assert.True(res.IsAccessDenied());
        Assert.True(await _app.WithDbAsync(db => db.WaterQualityAnalyses.AnyAsync(a => a.Id == 1)));
    }

    [Fact]
    public async Task Engineer_CannotManageUsersOrPlants()
    {
        var client = await _app.ClientAsync(AppFactory.EngineerEmail);
        Assert.True((await client.GetAsync("/Users")).IsAccessDenied());
        Assert.True((await client.GetAsync("/Plants/Delete/1")).IsAccessDenied());
    }

    [Fact]
    public async Task Admin_CannotLockOrDeleteOwnAccount()
    {
        var client = await _app.ClientAsync(AppFactory.AdminEmail);
        var adminId = await _app.WithDbAsync(db => db.Users.Where(u => u.Email == AppFactory.AdminEmail).Select(u => u.Id).SingleAsync());

        await client.PostFormAsync($"/Users/Delete/{adminId}", new(), tokenFrom: "/Users");
        await client.PostFormAsync($"/Users/ToggleLock/{adminId}", new(), tokenFrom: "/Users");

        var admin = await _app.WithDbAsync(db => db.Users.SingleOrDefaultAsync(u => u.Id == adminId));
        Assert.NotNull(admin);
        Assert.Null(admin!.LockoutEnd);
    }

    // ─────────────── Over-posting / IDOR ───────────────

    [Fact]
    public async Task EditComponent_CannotMoveRecordToAnotherPlant()
    {
        var client = await _app.ClientAsync(AppFactory.EngineerEmail);
        var component = await _app.WithDbAsync(db => db.PlantComponents.AsNoTracking().FirstAsync(c => c.PlantId == 1));

        var res = await client.PostFormAsync($"/Components/Edit/{component.Id}", new()
        {
            ["Id"] = component.Id.ToString(),
            ["PlantId"] = "2", // محاولة نقل السجل
            ["ComponentName"] = "Renamed",
            ["LifetimeDays"] = "120",
            ["LastReplacementDate"] = DateTime.Today.AddDays(-3).ToString("yyyy-MM-dd")
        });

        Assert.Equal(HttpStatusCode.Redirect, res.StatusCode);
        var after = await _app.WithDbAsync(db => db.PlantComponents.AsNoTracking().FirstAsync(c => c.Id == component.Id));
        Assert.Equal(1, after.PlantId);
        Assert.Equal("Renamed", after.ComponentName);
    }

    [Fact]
    public async Task CreateAnalysis_ForUnknownPlant_Returns404()
    {
        var client = await _app.ClientAsync(AppFactory.EngineerEmail);
        var res = await client.PostFormAsync("/WaterQuality/Create", new()
        {
            ["PlantId"] = "99999",
            ["AnalysisDate"] = DateTime.Now.AddHours(-1).ToString("yyyy-MM-ddTHH:mm"),
            ["TdsInlet"] = "800", ["TdsOutlet"] = "30", ["Ph"] = "7", ["Turbidity"] = "0.2"
        }, tokenFrom: "/WaterQuality/Create?plantId=1");
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }

    // ─────────────── التحقق من المدخلات ───────────────

    [Theory]
    [InlineData("Hacked", "100", "2024-01-01", "نوع النظام غير صالح")]
    [InlineData("RO", "-5", "2024-01-01", "الطاقة الإنتاجية يجب أن تكون")]
    [InlineData("RO", "100", "2099-01-01", "المستقبل")]
    public async Task CreatePlant_InvalidInput_IsRejected(string type, string capacity, string date, string expectedError)
    {
        var client = await _app.ClientAsync(AppFactory.AdminEmail);
        var before = await _app.WithDbAsync(db => db.Plants.CountAsync());

        var res = await client.PostFormAsync("/Plants/Create", new()
        {
            ["Name"] = "Invalid plant", ["Location"] = "x", ["Capacity"] = capacity,
            ["PlantType"] = type, ["InstallationDate"] = date
        });

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Contains(expectedError, await res.Content.ReadAsStringAsync());
        Assert.Equal(before, await _app.WithDbAsync(db => db.Plants.CountAsync()));
    }

    [Fact]
    public async Task CreateComponent_NegativeLifetime_IsRejected()
    {
        var client = await _app.ClientAsync(AppFactory.EngineerEmail);
        var res = await client.PostFormAsync("/Components/Create", new()
        {
            ["PlantId"] = "1", ["ComponentName"] = "x", ["LifetimeDays"] = "-10",
            ["LastReplacementDate"] = "2026-01-01"
        }, tokenFrom: "/Components/Create?plantId=1");
        Assert.Contains("العمر الافتراضي يجب أن يكون", await res.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task StoredXss_IsHtmlEncoded()
    {
        var client = await _app.ClientAsync(AppFactory.AdminEmail);
        const string payload = "<script>alert('x')</script>";
        var res = await client.PostFormAsync("/Plants/Create", new()
        {
            ["Name"] = payload, ["Location"] = "loc", ["Capacity"] = "100",
            ["PlantType"] = "RO", ["InstallationDate"] = "2024-01-01"
        });
        Assert.Equal(HttpStatusCode.Redirect, res.StatusCode);

        var html = await client.Http.GetStringAsync(res.Headers.Location!.OriginalString);
        Assert.DoesNotContain(payload, html);
        Assert.Contains("&lt;script&gt;", html);
    }

    [Fact]
    public async Task Search_SqlInjectionAttempt_IsHarmless()
    {
        var client = await _app.ClientAsync(AppFactory.AdminEmail);
        var res = await client.GetAsync("/Plants?q=" + Uri.EscapeDataString("'; DROP TABLE Plants;--"));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.True(await _app.WithDbAsync(db => db.Plants.AnyAsync()));
    }
}

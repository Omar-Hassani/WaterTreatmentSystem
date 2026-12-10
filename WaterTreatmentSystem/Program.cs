using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using WaterTreatmentSystem.Authorization;
using WaterTreatmentSystem.Data;
using WaterTreatmentSystem.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// إخفاء ترويسة "Server: Kestrel" حتى لا نكشف تقنية الخادم
builder.WebHost.ConfigureKestrel(o => o.AddServerHeader = false);

// ───────────── قاعدة البيانات ─────────────
// نص الاتصال لا يُخزَّن في appsettings.json؛ استخدم user-secrets في التطوير ومتغيرات البيئة في الإنتاج.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found. Set it with: " +
        "dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"<connection string>\"");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.Configure<AppOptions>(builder.Configuration.GetSection(AppOptions.Section));

// إخراج الحروف العربية كما هي بدلاً من &#x...; (الرموز الخطرة < > & " ' تبقى مُرمّزة دائماً)
builder.Services.Configure<Microsoft.Extensions.WebEncoders.WebEncoderOptions>(o =>
    o.TextEncoderSettings = new System.Text.Encodings.Web.TextEncoderSettings(System.Text.Unicode.UnicodeRanges.All));

// ───────────── الهوية والحسابات ─────────────
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.User.RequireUniqueEmail = true;
    options.Stores.MaxLengthForKeys = 128; // مطابق لمخطط قاعدة البيانات الحالي (كان يضبطه AddDefaultIdentity)

    options.Password.RequiredLength = 10;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;

    // قفل الحساب بعد 5 محاولات فاشلة لمدة 15 دقيقة (حماية من التخمين)
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders()
.AddErrorDescriber<ArabicIdentityErrorDescriber>();

// عند تعطيل حساب أو تغيير صلاحياته يُطرد المستخدم خلال دقيقة واحدة كحد أقصى
builder.Services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.FromMinutes(1));

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.Name = "wts.auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = "wts.csrf";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
});

// ───────────── الصلاحيات ─────────────
builder.Services.AddAuthorizationBuilder()
    // كل صفحة تتطلب تسجيل الدخول ما لم تُعلَّم صراحةً بـ [AllowAnonymous]
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy(AppPolicies.ManagePlants, p => p.RequireRole(AppRoles.Admin))
    .AddPolicy(AppPolicies.ManageUsers, p => p.RequireRole(AppRoles.Admin))
    .AddPolicy(AppPolicies.EditRecords, p => p.RequireRole(AppRoles.Admin, AppRoles.Engineer))
    .AddPolicy(AppPolicies.AddRecords, p => p.RequireRole(AppRoles.Admin, AppRoles.Engineer, AppRoles.Technician));

// ───────────── الحد من معدل الطلبات (Brute-force) ─────────────
var loginPermitLimit = builder.Configuration.GetValue("RateLimiting:LoginPermitPerMinute", 10);
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = loginPermitLimit,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

builder.Services.AddControllersWithViews(options =>
{
    // التحقق من رمز CSRF على كل طلب POST/PUT/DELETE تلقائياً حتى لو نُسيت الخاصية على أحد الأفعال
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

var app = builder.Build();

// ثقافة ثابتة لقراءة الأرقام العشرية والتواريخ بشكل موحّد مهما كانت لغة نظام الخادم
var culture = new CultureInfo("en-US");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture),
    SupportedCultures = new[] { culture },
    SupportedUICultures = new[] { culture }
});

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseStatusCodePagesWithReExecute("/Home/StatusCode/{0}");
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

await DbInitializer.InitializeAsync(app.Services, app.Configuration, app.Logger);

app.Run();

public partial class Program { }

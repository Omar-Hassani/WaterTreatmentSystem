using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WaterTreatmentSystem.Authorization;
using WaterTreatmentSystem.Models;

namespace WaterTreatmentSystem.Data
{
    /// <summary>
    /// تهيئة قاعدة البيانات عند التشغيل:
    /// 1) تطبيق الـ Migrations (اختياري عبر Database:AutoMigrate)
    /// 2) إنشاء الأدوار الثابتة
    /// 3) إنشاء حساب المدير الأول من الإعدادات (SeedAdmin:Email / SeedAdmin:Password) — لا توجد كلمات مرور داخل الكود
    /// 4) بيانات تجريبية اختيارية (Seed:DemoData) لبيئة التطوير فقط
    /// </summary>
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider services, IConfiguration config, ILogger logger)
        {
            using var scope = services.CreateScope();
            var sp = scope.ServiceProvider;
            var db = sp.GetRequiredService<ApplicationDbContext>();

            if (db.Database.IsRelational() && config.GetValue("Database:AutoMigrate", false))
            {
                logger.LogInformation("Applying database migrations...");
                await db.Database.MigrateAsync();
            }

            var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var role in AppRoles.All)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            await EnsureAdminAsync(sp.GetRequiredService<UserManager<IdentityUser>>(), config, logger);

            if (config.GetValue("Seed:DemoData", false))
                await SeedDemoDataAsync(db, logger);
        }

        private static async Task EnsureAdminAsync(UserManager<IdentityUser> userManager, IConfiguration config, ILogger logger)
        {
            // إذا وُجد أي مدير مسبقاً لا نفعل شيئاً
            if ((await userManager.GetUsersInRoleAsync(AppRoles.Admin)).Count > 0)
                return;

            var email = config["SeedAdmin:Email"];
            var password = config["SeedAdmin:Password"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning(
                    "No administrator exists. Set 'SeedAdmin:Email' and 'SeedAdmin:Password' " +
                    "(user-secrets or environment variables) to create the first admin account.");
                return;
            }

            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    logger.LogError("Failed to create admin user: {Errors}", string.Join("; ", result.Errors.Select(e => e.Description)));
                    return;
                }
            }

            await userManager.AddToRoleAsync(user, AppRoles.Admin);
            logger.LogInformation("Administrator account '{Email}' is ready.", email);
        }

        private static async Task SeedDemoDataAsync(ApplicationDbContext db, ILogger logger)
        {
            if (await db.Plants.AnyAsync()) return;

            var today = DateTime.Today;
            var rnd = new Random(42);

            Plant MakePlant(string name, string location, double capacity, string type, int ageYears) => new()
            {
                Name = name,
                Location = location,
                Capacity = capacity,
                PlantType = type,
                InstallationDate = today.AddYears(-ageYears).AddDays(-rnd.Next(0, 300))
            };

            var plants = new[]
            {
                MakePlant("محطة التحلية الشمالية", "اللاذقية - المنطقة الصناعية", 1200, PlantTypes.RO, 4),
                MakePlant("محطة الترشيح المركزية", "دمشق - الكسوة", 3500, PlantTypes.UF, 7),
                MakePlant("محطة الريف الشرقي", "حمص - طريق تدمر", 450, PlantTypes.RO, 2),
                MakePlant("محطة المدينة الجامعية", "حلب - الحمدانية", 800, PlantTypes.Nano, 1)
            };

            foreach (var (plant, idx) in plants.Select((p, i) => (p, i)))
            {
                for (var d = 10; d >= 0; d--)
                {
                    var inlet = 900 + rnd.Next(-150, 250);
                    // المحطة الثالثة تعاني من تدهور الأغشية في آخر تحليل
                    var outlet = idx == 2 && d == 0 ? 640 : 25 + rnd.Next(0, 60);
                    plant.QualityAnalyses.Add(new WaterQualityAnalysis
                    {
                        AnalysisDate = today.AddDays(-d * 3).AddHours(9 + rnd.Next(0, 6)),
                        TdsInlet = inlet,
                        TdsOutlet = outlet,
                        Ph = Math.Round(6.9 + rnd.NextDouble() * 0.9, 2),
                        Turbidity = Math.Round(0.1 + rnd.NextDouble() * 0.5, 2)
                    });
                }

                plant.Components.Add(new PlantComponent { ComponentName = "فلتر قطني 5 ميكرون", LifetimeDays = 90, LastReplacementDate = today.AddDays(-(idx == 1 ? 95 : 40 + idx * 10)) });
                plant.Components.Add(new PlantComponent { ComponentName = "فلتر كربون منشّط", LifetimeDays = 180, LastReplacementDate = today.AddDays(-(idx == 0 ? 170 : 60)) });
                plant.Components.Add(new PlantComponent { ComponentName = "أغشية RO رئيسية", LifetimeDays = 730, LastReplacementDate = today.AddDays(-300 - idx * 50) });

                plant.MaintenanceLogs.Add(new MaintenanceLog { MaintenanceDate = today.AddDays(-5 - idx), Description = "غسيل كيميائي CIP للأغشية باستخدام حمض الستريك", Cost = 450000 + idx * 25000, TechnicianName = "م. أحمد الخطيب" });
                plant.MaintenanceLogs.Add(new MaintenanceLog { MaintenanceDate = today.AddDays(-40 - idx * 3), Description = "تنظيف خزان الموازنة وفحص مضخة الضغط العالي", Cost = 175000, TechnicianName = "فني. سامر يوسف" });
            }

            db.Plants.AddRange(plants);
            await db.SaveChangesAsync();
            logger.LogInformation("Demo data seeded ({Count} plants).", plants.Length);
        }
    }
}

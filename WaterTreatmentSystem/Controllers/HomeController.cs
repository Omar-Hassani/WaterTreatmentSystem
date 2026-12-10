using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WaterTreatmentSystem.Data;
using WaterTreatmentSystem.Infrastructure;
using WaterTreatmentSystem.Models;

namespace WaterTreatmentSystem.Controllers
{
    public class HomeController : AppController
    {
        private readonly ApplicationDbContext _context;
        private readonly AppOptions _options;

        public HomeController(ApplicationDbContext context, IOptions<AppOptions> options)
        {
            _context = context;
            _options = options.Value;
        }

        /// <summary>لوحة المعلومات العامة لجميع المحطات.</summary>
        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var monthStart = new DateTime(today.Year, today.Month, 1);
            var warnUntil = today.AddDays(_options.ComponentWarningDays);

            var plants = await _context.Plants
                .AsNoTracking()
                .Include(p => p.Components)
                .Include(p => p.QualityAnalyses)
                .AsSplitQuery()
                .ToListAsync();

            var vm = new DashboardViewModel
            {
                PlantCount = plants.Count,
                TotalCapacity = plants.Sum(p => p.Capacity)
            };

            var rejections = new List<double>();
            foreach (var plant in plants.OrderBy(p => p.Name))
            {
                var latest = plant.QualityAnalyses.OrderByDescending(a => a.AnalysisDate).FirstOrDefault();
                if (latest != null)
                {
                    vm.PlantsWithAnalysis++;
                    rejections.Add(latest.SaltRejectionRate);
                    if (latest.IsCompliant)
                    {
                        vm.CompliantPlants++;
                    }
                    else
                    {
                        var reasons = new List<string>();
                        if (!latest.TdsOk) reasons.Add($"TDS {latest.TdsOutlet:0.#} ppm");
                        if (!latest.PhOk) reasons.Add($"pH {latest.Ph:0.##}");
                        if (!latest.TurbidityOk) reasons.Add($"عكارة {latest.Turbidity:0.##} NTU");
                        vm.Alerts.Add(new DashboardAlert(AlertSeverity.Danger, "bi-droplet-half",
                            $"{plant.Name}: جودة المياه خارج المواصفة",
                            string.Join(" • ", reasons), plant.Id, "quality"));
                    }
                }

                foreach (var c in plant.Components)
                {
                    if (c.NeedsUrgentReplacement)
                    {
                        vm.OverdueComponents++;
                        vm.Alerts.Add(new DashboardAlert(AlertSeverity.Danger, "bi-exclamation-octagon",
                            $"{plant.Name}: {c.ComponentName}",
                            $"انتهت الصلاحية منذ {Math.Abs(c.DaysRemaining)} يوم", plant.Id, "components"));
                    }
                    else if (c.NextReplacementDate.Date <= warnUntil)
                    {
                        vm.DueSoonComponents++;
                        vm.Alerts.Add(new DashboardAlert(AlertSeverity.Warning, "bi-hourglass-split",
                            $"{plant.Name}: {c.ComponentName}",
                            $"يستحق التبديل خلال {c.DaysRemaining} يوم", plant.Id, "components"));
                    }
                }
            }

            vm.AverageRejection = rejections.Count > 0 ? Math.Round(rejections.Average(), 1) : null;
            vm.Alerts = vm.Alerts.OrderBy(a => a.Severity).ToList();

            var monthLogs = _context.MaintenanceLogs.Where(m => m.MaintenanceDate >= monthStart);
            vm.MaintenanceCountThisMonth = await monthLogs.CountAsync();
            vm.MaintenanceCostThisMonth = vm.MaintenanceCountThisMonth == 0 ? 0 : await monthLogs.SumAsync(m => m.Cost);

            vm.RecentAnalyses = await _context.WaterQualityAnalyses
                .AsNoTracking()
                .Include(a => a.Plant)
                .OrderByDescending(a => a.AnalysisDate)
                .Take(6)
                .ToListAsync();

            vm.RecentMaintenance = await _context.MaintenanceLogs
                .AsNoTracking()
                .Include(m => m.Plant)
                .OrderByDescending(m => m.MaintenanceDate)
                .Take(5)
                .ToListAsync();

            return View(vm);
        }

        [AllowAnonymous]
        [IgnoreAntiforgeryToken]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
            View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier, StatusCode = 500 });

        [AllowAnonymous]
        [IgnoreAntiforgeryToken]
        [Route("Home/StatusCode/{code:int}")]
        public new IActionResult StatusCode(int code) =>
            View("Error", new ErrorViewModel { StatusCode = code });
    }
}

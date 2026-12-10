using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WaterTreatmentSystem.Authorization;
using WaterTreatmentSystem.Data;
using WaterTreatmentSystem.Models;

namespace WaterTreatmentSystem.Controllers
{
    public class PlantsController : AppController
    {
        private readonly ApplicationDbContext _context;

        public PlantsController(ApplicationDbContext context) => _context = context;

        // GET: /Plants?q=..&type=..&status=alert|ok
        public async Task<IActionResult> Index(string? q, string? type, string? status)
        {
            var query = _context.Plants
                .AsNoTracking()
                .Include(p => p.Components)
                .Include(p => p.QualityAnalyses)
                .AsSplitQuery()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                if (q.Length > 100) q = q[..100];
                query = query.Where(p => p.Name.Contains(q) || p.Location.Contains(q));
            }

            if (!string.IsNullOrWhiteSpace(type) && PlantTypes.All.Any(t => t.Value == type))
                query = query.Where(p => p.PlantType == type);
            else
                type = null;

            var plants = await query.OrderBy(p => p.Name).ToListAsync();

            if (status is "alert" or "ok")
            {
                plants = plants.Where(p =>
                {
                    var latest = p.QualityAnalyses.OrderByDescending(a => a.AnalysisDate).FirstOrDefault();
                    var hasAlert = (latest != null && !latest.IsCompliant) || p.Components.Any(c => c.NeedsUrgentReplacement);
                    return status == "alert" ? hasAlert : !hasAlert;
                }).ToList();
            }
            else
            {
                status = null;
            }

            return View(new PlantListViewModel
            {
                Plants = plants,
                Search = q,
                Type = type,
                Status = status,
                TotalCount = await _context.Plants.CountAsync()
            });
        }

        // GET: /Plants/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var plant = await _context.Plants
                .AsNoTracking()
                .Include(p => p.QualityAnalyses)
                .Include(p => p.Components)
                .Include(p => p.MaintenanceLogs)
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.Id == id);

            return plant == null ? NotFound() : View(plant);
        }

        [Authorize(Policy = AppPolicies.ManagePlants)]
        public IActionResult Create() => View(new Plant());

        [HttpPost]
        [Authorize(Policy = AppPolicies.ManagePlants)]
        public async Task<IActionResult> Create([Bind("Name,Location,Capacity,PlantType,InstallationDate")] Plant plant)
        {
            if (!ModelState.IsValid) return View(plant);

            _context.Plants.Add(plant);
            await _context.SaveChangesAsync();
            FlashSuccess($"تمت إضافة المحطة «{plant.Name}» بنجاح.");
            return RedirectToAction(nameof(Details), new { id = plant.Id });
        }

        [Authorize(Policy = AppPolicies.ManagePlants)]
        public async Task<IActionResult> Edit(int id)
        {
            var plant = await _context.Plants.FindAsync(id);
            return plant == null ? NotFound() : View(plant);
        }

        [HttpPost]
        [Authorize(Policy = AppPolicies.ManagePlants)]
        public async Task<IActionResult> Edit(int id, IFormCollection _)
        {
            var plant = await _context.Plants.FindAsync(id);
            if (plant == null) return NotFound();

            // تحديث الحقول المسموح بها فقط (حماية من Over-posting)
            var updated = await TryUpdateModelAsync(plant, "",
                p => p.Name, p => p.Location, p => p.Capacity, p => p.PlantType, p => p.InstallationDate);

            if (!updated || !ModelState.IsValid) return View(plant);

            await _context.SaveChangesAsync();
            FlashSuccess("تم حفظ تعديلات المحطة.");
            return RedirectToAction(nameof(Details), new { id });
        }

        [Authorize(Policy = AppPolicies.ManagePlants)]
        public async Task<IActionResult> Delete(int id)
        {
            var plant = await _context.Plants.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            if (plant == null) return NotFound();

            return View(new PlantDeleteViewModel
            {
                Plant = plant,
                AnalysesCount = await _context.WaterQualityAnalyses.CountAsync(a => a.PlantId == id),
                ComponentsCount = await _context.PlantComponents.CountAsync(c => c.PlantId == id),
                MaintenanceCount = await _context.MaintenanceLogs.CountAsync(m => m.PlantId == id)
            });
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Policy = AppPolicies.ManagePlants)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var plant = await _context.Plants.FindAsync(id);
            if (plant == null) return NotFound();

            _context.Plants.Remove(plant);
            await _context.SaveChangesAsync();
            FlashSuccess($"تم حذف المحطة «{plant.Name}» وجميع سجلاتها.");
            return RedirectToAction(nameof(Index));
        }
    }
}

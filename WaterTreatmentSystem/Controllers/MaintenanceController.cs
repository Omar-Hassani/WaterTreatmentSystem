using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WaterTreatmentSystem.Authorization;
using WaterTreatmentSystem.Data;
using WaterTreatmentSystem.Models;

namespace WaterTreatmentSystem.Controllers
{
    /// <summary>سجل أوامر الصيانة الفنية والوقائية.</summary>
    public class MaintenanceController : AppController
    {
        private const string Tab = "maintenance";
        private readonly ApplicationDbContext _context;

        public MaintenanceController(ApplicationDbContext context) => _context = context;

        [Authorize(Policy = AppPolicies.AddRecords)]
        public async Task<IActionResult> Create(int plantId)
        {
            var plant = await _context.Plants.FindAsync(plantId);
            if (plant == null) return NotFound();

            ViewBag.PlantName = plant.Name;
            return View(new MaintenanceLog { PlantId = plantId });
        }

        [HttpPost]
        [Authorize(Policy = AppPolicies.AddRecords)]
        public async Task<IActionResult> Create([Bind("PlantId,MaintenanceDate,Description,Cost,TechnicianName")] MaintenanceLog log)
        {
            var plant = await _context.Plants.FindAsync(log.PlantId);
            if (plant == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.PlantName = plant.Name;
                return View(log);
            }

            _context.MaintenanceLogs.Add(log);
            await _context.SaveChangesAsync();
            FlashSuccess("تم تدوين أمر الصيانة.");
            return RedirectToPlant(log.PlantId, Tab);
        }

        [Authorize(Policy = AppPolicies.EditRecords)]
        public async Task<IActionResult> Edit(int id)
        {
            var log = await _context.MaintenanceLogs.Include(l => l.Plant).FirstOrDefaultAsync(l => l.Id == id);
            if (log == null) return NotFound();

            ViewBag.PlantName = log.Plant?.Name;
            return View(log);
        }

        [HttpPost]
        [Authorize(Policy = AppPolicies.EditRecords)]
        public async Task<IActionResult> Edit(int id, IFormCollection _)
        {
            var log = await _context.MaintenanceLogs.Include(l => l.Plant).FirstOrDefaultAsync(l => l.Id == id);
            if (log == null) return NotFound();

            var updated = await TryUpdateModelAsync(log, "",
                l => l.MaintenanceDate, l => l.Description, l => l.Cost, l => l.TechnicianName);

            if (!updated || !ModelState.IsValid)
            {
                ViewBag.PlantName = log.Plant?.Name;
                return View(log);
            }

            await _context.SaveChangesAsync();
            FlashSuccess("تم تحديث أمر الصيانة.");
            return RedirectToPlant(log.PlantId, Tab);
        }

        [HttpPost]
        [Authorize(Policy = AppPolicies.EditRecords)]
        public async Task<IActionResult> Delete(int id)
        {
            var log = await _context.MaintenanceLogs.FindAsync(id);
            if (log == null) return NotFound();

            _context.MaintenanceLogs.Remove(log);
            await _context.SaveChangesAsync();
            FlashSuccess("تم حذف أمر الصيانة.");
            return RedirectToPlant(log.PlantId, Tab);
        }
    }
}

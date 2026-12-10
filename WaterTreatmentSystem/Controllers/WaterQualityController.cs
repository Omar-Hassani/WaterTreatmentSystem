using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WaterTreatmentSystem.Authorization;
using WaterTreatmentSystem.Data;
using WaterTreatmentSystem.Models;

namespace WaterTreatmentSystem.Controllers
{
    /// <summary>التحاليل المخبرية لجودة المياه.</summary>
    public class WaterQualityController : AppController
    {
        private const string Tab = "quality";
        private readonly ApplicationDbContext _context;

        public WaterQualityController(ApplicationDbContext context) => _context = context;

        [Authorize(Policy = AppPolicies.AddRecords)]
        public async Task<IActionResult> Create(int plantId)
        {
            var plant = await _context.Plants.FindAsync(plantId);
            if (plant == null) return NotFound();

            ViewBag.PlantName = plant.Name;
            var now = DateTime.Now;
            return View(new WaterQualityAnalysis
            {
                PlantId = plantId,
                AnalysisDate = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0)
            });
        }

        [HttpPost]
        [Authorize(Policy = AppPolicies.AddRecords)]
        public async Task<IActionResult> Create([Bind("PlantId,AnalysisDate,TdsInlet,TdsOutlet,Ph,Turbidity")] WaterQualityAnalysis analysis)
        {
            var plant = await _context.Plants.FindAsync(analysis.PlantId);
            if (plant == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.PlantName = plant.Name;
                return View(analysis);
            }

            _context.WaterQualityAnalyses.Add(analysis);
            await _context.SaveChangesAsync();

            if (analysis.IsCompliant)
                FlashSuccess($"تم توثيق العينة — مطابقة للمواصفات (حجز الأملاح \u2066{analysis.SaltRejectionRate}%\u2069).");
            else
                FlashError("تم توثيق العينة — تنبيه: النتائج خارج المواصفات القياسية!");

            return RedirectToPlant(analysis.PlantId, Tab);
        }

        [Authorize(Policy = AppPolicies.EditRecords)]
        public async Task<IActionResult> Edit(int id)
        {
            var analysis = await _context.WaterQualityAnalyses.Include(a => a.Plant).FirstOrDefaultAsync(a => a.Id == id);
            if (analysis == null) return NotFound();

            ViewBag.PlantName = analysis.Plant?.Name;
            return View(analysis);
        }

        [HttpPost]
        [Authorize(Policy = AppPolicies.EditRecords)]
        public async Task<IActionResult> Edit(int id, IFormCollection _)
        {
            var analysis = await _context.WaterQualityAnalyses.Include(a => a.Plant).FirstOrDefaultAsync(a => a.Id == id);
            if (analysis == null) return NotFound();

            var updated = await TryUpdateModelAsync(analysis, "",
                a => a.AnalysisDate, a => a.TdsInlet, a => a.TdsOutlet, a => a.Ph, a => a.Turbidity);

            if (!updated || !ModelState.IsValid)
            {
                ViewBag.PlantName = analysis.Plant?.Name;
                return View(analysis);
            }

            await _context.SaveChangesAsync();
            FlashSuccess("تم حفظ تعديلات التحليل المخبري.");
            return RedirectToPlant(analysis.PlantId, Tab);
        }

        [HttpPost]
        [Authorize(Policy = AppPolicies.EditRecords)]
        public async Task<IActionResult> Delete(int id)
        {
            var analysis = await _context.WaterQualityAnalyses.FindAsync(id);
            if (analysis == null) return NotFound();

            _context.WaterQualityAnalyses.Remove(analysis);
            await _context.SaveChangesAsync();
            FlashSuccess("تم حذف العينة المخبرية.");
            return RedirectToPlant(analysis.PlantId, Tab);
        }
    }
}

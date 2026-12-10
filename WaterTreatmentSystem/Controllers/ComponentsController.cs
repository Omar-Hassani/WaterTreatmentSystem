using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WaterTreatmentSystem.Authorization;
using WaterTreatmentSystem.Data;
using WaterTreatmentSystem.Models;

namespace WaterTreatmentSystem.Controllers
{
    /// <summary>الفلاتر والأغشية والمستهلكات المرتبطة بمحطة.</summary>
    public class ComponentsController : AppController
    {
        private const string Tab = "components";
        private readonly ApplicationDbContext _context;

        public ComponentsController(ApplicationDbContext context) => _context = context;

        [Authorize(Policy = AppPolicies.EditRecords)]
        public async Task<IActionResult> Create(int plantId)
        {
            var plant = await _context.Plants.FindAsync(plantId);
            if (plant == null) return NotFound();

            ViewBag.PlantName = plant.Name;
            return View(new PlantComponent { PlantId = plantId });
        }

        [HttpPost]
        [Authorize(Policy = AppPolicies.EditRecords)]
        public async Task<IActionResult> Create([Bind("PlantId,ComponentName,LifetimeDays,LastReplacementDate")] PlantComponent component)
        {
            var plant = await _context.Plants.FindAsync(component.PlantId);
            if (plant == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.PlantName = plant.Name;
                return View(component);
            }

            _context.PlantComponents.Add(component);
            await _context.SaveChangesAsync();
            FlashSuccess($"تم ربط «{component.ComponentName}» وتفعيل تتبع الصلاحية.");
            return RedirectToPlant(component.PlantId, Tab);
        }

        [Authorize(Policy = AppPolicies.EditRecords)]
        public async Task<IActionResult> Edit(int id)
        {
            var component = await _context.PlantComponents.Include(c => c.Plant).FirstOrDefaultAsync(c => c.Id == id);
            if (component == null) return NotFound();

            ViewBag.PlantName = component.Plant?.Name;
            return View(component);
        }

        [HttpPost]
        [Authorize(Policy = AppPolicies.EditRecords)]
        public async Task<IActionResult> Edit(int id, IFormCollection _)
        {
            var component = await _context.PlantComponents.Include(c => c.Plant).FirstOrDefaultAsync(c => c.Id == id);
            if (component == null) return NotFound();

            // PlantId غير قابل للتعديل: لا يمكن نقل السجل إلى محطة أخرى
            var updated = await TryUpdateModelAsync(component, "",
                c => c.ComponentName, c => c.LifetimeDays, c => c.LastReplacementDate);

            if (!updated || !ModelState.IsValid)
            {
                ViewBag.PlantName = component.Plant?.Name;
                return View(component);
            }

            await _context.SaveChangesAsync();
            FlashSuccess("تم حفظ تعديلات المكوّن.");
            return RedirectToPlant(component.PlantId, Tab);
        }

        /// <summary>تسجيل تبديل الفلتر اليوم بنقرة واحدة (يعيد ضبط عدّاد الصلاحية).</summary>
        [HttpPost]
        [Authorize(Policy = AppPolicies.AddRecords)]
        public async Task<IActionResult> MarkReplaced(int id)
        {
            var component = await _context.PlantComponents.FindAsync(id);
            if (component == null) return NotFound();

            component.LastReplacementDate = DateTime.Today;
            await _context.SaveChangesAsync();
            FlashSuccess($"تم تسجيل تبديل «{component.ComponentName}» بتاريخ اليوم.");
            return RedirectToPlant(component.PlantId, Tab);
        }

        [HttpPost]
        [Authorize(Policy = AppPolicies.EditRecords)]
        public async Task<IActionResult> Delete(int id)
        {
            var component = await _context.PlantComponents.FindAsync(id);
            if (component == null) return NotFound();

            _context.PlantComponents.Remove(component);
            await _context.SaveChangesAsync();
            FlashSuccess("تم حذف المكوّن من سجلات التتبع.");
            return RedirectToPlant(component.PlantId, Tab);
        }
    }
}

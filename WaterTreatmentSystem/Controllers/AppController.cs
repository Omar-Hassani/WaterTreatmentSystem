using Microsoft.AspNetCore.Mvc;

namespace WaterTreatmentSystem.Controllers
{
    /// <summary>متحكم أساسي يوفّر رسائل التنبيه (Flash messages) التي تظهر بعد إعادة التوجيه.</summary>
    public abstract class AppController : Controller
    {
        protected void FlashSuccess(string message) => TempData["Flash.Success"] = message;
        protected void FlashError(string message) => TempData["Flash.Error"] = message;

        protected IActionResult RedirectToPlant(int plantId, string? tab = null) =>
            RedirectToAction("Details", "Plants", new { id = plantId }, tab);
    }
}

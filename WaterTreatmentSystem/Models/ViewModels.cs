using System.ComponentModel.DataAnnotations;

namespace WaterTreatmentSystem.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public int StatusCode { get; set; } = 500;
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }

    // ===================== لوحة المعلومات =====================

    public enum AlertSeverity { Danger, Warning }

    public record DashboardAlert(AlertSeverity Severity, string Icon, string Title, string Detail, int PlantId, string? Fragment);

    public class DashboardViewModel
    {
        public int PlantCount { get; set; }
        public double TotalCapacity { get; set; }
        public int PlantsWithAnalysis { get; set; }
        public int CompliantPlants { get; set; }
        public int OverdueComponents { get; set; }
        public int DueSoonComponents { get; set; }
        public decimal MaintenanceCostThisMonth { get; set; }
        public int MaintenanceCountThisMonth { get; set; }
        public double? AverageRejection { get; set; }

        public List<DashboardAlert> Alerts { get; set; } = new();
        public List<WaterQualityAnalysis> RecentAnalyses { get; set; } = new();
        public List<MaintenanceLog> RecentMaintenance { get; set; } = new();

        public int CompliancePercent => PlantsWithAnalysis == 0 ? 0 : (int)Math.Round(100.0 * CompliantPlants / PlantsWithAnalysis);
    }

    // ===================== قائمة المحطات =====================

    public class PlantListViewModel
    {
        public IReadOnlyList<Plant> Plants { get; set; } = Array.Empty<Plant>();
        public string? Search { get; set; }
        public string? Type { get; set; }
        public string? Status { get; set; }
        public int TotalCount { get; set; }
        public bool IsFiltered => !string.IsNullOrWhiteSpace(Search) || !string.IsNullOrWhiteSpace(Type) || !string.IsNullOrWhiteSpace(Status);
    }

    public class PlantDeleteViewModel
    {
        public Plant Plant { get; set; } = null!;
        public int AnalysesCount { get; set; }
        public int ComponentsCount { get; set; }
        public int MaintenanceCount { get; set; }
    }

    // ===================== الحساب =====================

    public class LoginViewModel
    {
        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        [StringLength(256)]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [DataType(DataType.Password)]
        [StringLength(128)]
        [Display(Name = "كلمة المرور")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "تذكرني على هذا الجهاز")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }

    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "كلمة المرور الحالية مطلوبة")]
        [DataType(DataType.Password)]
        [Display(Name = "كلمة المرور الحالية")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "كلمة المرور الجديدة مطلوبة")]
        [StringLength(128, MinimumLength = 10, ErrorMessage = "كلمة المرور يجب أن تكون {2} أحرف على الأقل")]
        [DataType(DataType.Password)]
        [Display(Name = "كلمة المرور الجديدة")]
        public string NewPassword { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "تأكيد كلمة المرور الجديدة")]
        [Compare(nameof(NewPassword), ErrorMessage = "كلمتا المرور غير متطابقتين")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    // ===================== المستخدمون =====================

    public class UserListItem
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Role { get; set; }
        public bool IsLockedOut { get; set; }
        public bool IsCurrentUser { get; set; }
    }

    public class CreateUserViewModel
    {
        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        [StringLength(256)]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "الدور مطلوب")]
        [Display(Name = "الدور / الصلاحية")]
        public string Role { get; set; } = Authorization.AppRoles.Technician;

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [StringLength(128, MinimumLength = 10, ErrorMessage = "كلمة المرور يجب أن تكون {2} أحرف على الأقل")]
        [DataType(DataType.Password)]
        [Display(Name = "كلمة المرور المبدئية")]
        public string Password { get; set; } = string.Empty;
    }
}

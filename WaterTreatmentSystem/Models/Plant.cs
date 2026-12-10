using System.ComponentModel.DataAnnotations;

namespace WaterTreatmentSystem.Models
{
    public class Plant : IValidatableObject
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المحطة مطلوب")]
        [Display(Name = "اسم المحطة")]
        [StringLength(100, ErrorMessage = "اسم المحطة يجب ألا يتجاوز {1} حرفاً")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "الموقع مطلوب")]
        [Display(Name = "الموقع / العنوان")]
        [StringLength(200, ErrorMessage = "الموقع يجب ألا يتجاوز {1} حرفاً")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "الطاقة الإنتاجية مطلوبة")]
        [Display(Name = "الطاقة الإنتاجية (م³/يوم)")]
        [Range(1, 1000000, ErrorMessage = "الطاقة الإنتاجية يجب أن تكون بين {1} و {2}")]
        public double Capacity { get; set; }

        [Required(ErrorMessage = "نوع النظام مطلوب")]
        [Display(Name = "نوع النظام المعالج")]
        [StringLength(20)]
        [RegularExpression(PlantTypes.ValidationPattern, ErrorMessage = "نوع النظام غير صالح")]
        public string PlantType { get; set; } = string.Empty;

        [Required(ErrorMessage = "تاريخ التركيب مطلوب")]
        [Display(Name = "تاريخ التركيب والتشغيل")]
        [DataType(DataType.Date)]
        public DateTime InstallationDate { get; set; } = DateTime.Today;

        public virtual ICollection<WaterQualityAnalysis> QualityAnalyses { get; set; } = new List<WaterQualityAnalysis>();
        public virtual ICollection<PlantComponent> Components { get; set; } = new List<PlantComponent>();
        public virtual ICollection<MaintenanceLog> MaintenanceLogs { get; set; } = new List<MaintenanceLog>();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (InstallationDate.Date > DateTime.Today)
                yield return new ValidationResult("تاريخ التركيب لا يمكن أن يكون في المستقبل", new[] { nameof(InstallationDate) });

            if (InstallationDate.Year < 1950)
                yield return new ValidationResult("تاريخ التركيب غير منطقي", new[] { nameof(InstallationDate) });
        }
    }
}

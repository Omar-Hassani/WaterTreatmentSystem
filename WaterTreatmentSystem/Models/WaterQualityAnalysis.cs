using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WaterTreatmentSystem.Models
{
    public class WaterQualityAnalysis : IValidatableObject
    {
        // حدود معايير مياه الشرب المستخدمة في تقييم المطابقة
        public const double MaxTdsOutlet = 500;
        public const double MinPh = 6.5;
        public const double MaxPh = 8.5;
        public const double MaxTurbidity = 1.0;

        [Key]
        public int Id { get; set; }

        [Display(Name = "المحطة")]
        public int PlantId { get; set; }

        [ForeignKey(nameof(PlantId))]
        public virtual Plant? Plant { get; set; }

        [Required(ErrorMessage = "تاريخ التحليل مطلوب")]
        [Display(Name = "تاريخ ووقت الفحص")]
        public DateTime AnalysisDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "نسبة أملاح المياه الخام مطلوبة")]
        [Display(Name = "ملوحة مياه الدخول (TDS Inlet)")]
        [Range(0, 100000, ErrorMessage = "القيمة يجب أن تكون بين {1} و {2} ppm")]
        public double TdsInlet { get; set; }

        [Required(ErrorMessage = "نسبة أملاح المياه المنتجة مطلوبة")]
        [Display(Name = "ملوحة المياه المنتجة (TDS Outlet)")]
        [Range(0, 100000, ErrorMessage = "القيمة يجب أن تكون بين {1} و {2} ppm")]
        public double TdsOutlet { get; set; }

        [Required(ErrorMessage = "درجة الحموضة مطلوبة")]
        [Display(Name = "درجة الحموضة (pH)")]
        [Range(0, 14, ErrorMessage = "قيمة pH يجب أن تكون بين 0 و 14")]
        public double Ph { get; set; }

        [Required(ErrorMessage = "درجة العكارة مطلوبة")]
        [Display(Name = "العكارة (Turbidity)")]
        [Range(0, 4000, ErrorMessage = "العكارة يجب أن تكون بين {1} و {2} NTU")]
        public double Turbidity { get; set; }

        /// <summary>نسبة حجز الأملاح % = ((الداخل - الخارج) / الداخل) × 100</summary>
        [NotMapped]
        [Display(Name = "نسبة حجز الأملاح")]
        public double SaltRejectionRate
        {
            get
            {
                if (TdsInlet <= 0) return 0;
                return Math.Round((TdsInlet - TdsOutlet) / TdsInlet * 100, 2);
            }
        }

        [NotMapped] public bool TdsOk => TdsOutlet <= MaxTdsOutlet;
        [NotMapped] public bool PhOk => Ph >= MinPh && Ph <= MaxPh;
        [NotMapped] public bool TurbidityOk => Turbidity <= MaxTurbidity;

        /// <summary>مطابقة العينة لمعايير مياه الشرب (TDS ≤ 500، pH بين 6.5 و 8.5، عكارة ≤ 1 NTU).</summary>
        [NotMapped]
        [Display(Name = "حالة المطابقة للمواصفات")]
        public bool IsCompliant => TdsOk && PhOk && TurbidityOk;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // نسمح بفارق يوم واحد لتجنّب مشاكل اختلاف المنطقة الزمنية بين المتصفح والخادم
            if (AnalysisDate > DateTime.Now.AddDays(1))
                yield return new ValidationResult("تاريخ التحليل لا يمكن أن يكون في المستقبل", new[] { nameof(AnalysisDate) });
        }
    }
}

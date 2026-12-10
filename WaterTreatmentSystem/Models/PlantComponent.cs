using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WaterTreatmentSystem.Models
{
    public class PlantComponent : IValidatableObject
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "المحطة")]
        public int PlantId { get; set; }

        [ForeignKey(nameof(PlantId))]
        public virtual Plant? Plant { get; set; }

        [Required(ErrorMessage = "اسم الجزء أو المستهلك مطلوب")]
        [Display(Name = "اسم الفلتر / الجزء المستهلك")]
        [StringLength(100, ErrorMessage = "الاسم يجب ألا يتجاوز {1} حرفاً")]
        public string ComponentName { get; set; } = string.Empty; // مثال: RO Membrane, Carbon Filter

        [Required(ErrorMessage = "العمر الافتراضي مطلوب")]
        [Display(Name = "العمر الافتراضي (بالأيام)")]
        [Range(1, 7300, ErrorMessage = "العمر الافتراضي يجب أن يكون بين {1} و {2} يوماً")]
        public int LifetimeDays { get; set; }

        [Required(ErrorMessage = "تاريخ آخر تبديل مطلوب")]
        [Display(Name = "تاريخ التركيب / آخر تبديل")]
        [DataType(DataType.Date)]
        public DateTime LastReplacementDate { get; set; } = DateTime.Today;

        /// <summary>تاريخ التبديل القادم = آخر تبديل + العمر الافتراضي.</summary>
        [NotMapped]
        [Display(Name = "تاريخ التبديل القادم")]
        public DateTime NextReplacementDate => LastReplacementDate.AddDays(LifetimeDays);

        /// <summary>الأيام المتبقية (سالبة إذا انتهت الصلاحية).</summary>
        [NotMapped]
        public int DaysRemaining => (NextReplacementDate.Date - DateTime.Today).Days;

        /// <summary>نسبة العمر المستهلك (0 - 100) لعرض شريط التقدم.</summary>
        [NotMapped]
        public int LifeUsedPercent
        {
            get
            {
                if (LifetimeDays <= 0) return 100;
                var used = (DateTime.Today - LastReplacementDate.Date).TotalDays / LifetimeDays * 100;
                return (int)Math.Clamp(Math.Round(used), 0, 100);
            }
        }

        [NotMapped]
        [Display(Name = "حالة الجزء")]
        public bool NeedsUrgentReplacement => DateTime.Today >= NextReplacementDate.Date;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (LastReplacementDate.Date > DateTime.Today)
                yield return new ValidationResult("تاريخ آخر تبديل لا يمكن أن يكون في المستقبل", new[] { nameof(LastReplacementDate) });
        }
    }
}

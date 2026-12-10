using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WaterTreatmentSystem.Models
{
    public class MaintenanceLog : IValidatableObject
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "المحطة")]
        public int PlantId { get; set; }

        [ForeignKey(nameof(PlantId))]
        public virtual Plant? Plant { get; set; }

        [Required(ErrorMessage = "تاريخ الصيانة مطلوب")]
        [Display(Name = "تاريخ تنفيذ الصيانة")]
        [DataType(DataType.Date)]
        public DateTime MaintenanceDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "وصف الصيانة مطلوب")]
        [Display(Name = "تفاصيل الخدمة والصيانة المنفذة")]
        [StringLength(2000, ErrorMessage = "الوصف يجب ألا يتجاوز {1} حرف")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "التكلفة مطلوبة")]
        [Display(Name = "التكلفة الإجمالية")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0", "999999999999", ErrorMessage = "التكلفة يجب أن تكون قيمة موجبة")]
        public decimal Cost { get; set; }

        [Required(ErrorMessage = "اسم الفني مطلوب")]
        [Display(Name = "المهندس / الفني المسؤول")]
        [StringLength(100, ErrorMessage = "الاسم يجب ألا يتجاوز {1} حرفاً")]
        public string TechnicianName { get; set; } = string.Empty;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (MaintenanceDate.Date > DateTime.Today)
                yield return new ValidationResult("لا يمكن تدوين صيانة بتاريخ مستقبلي", new[] { nameof(MaintenanceDate) });
        }
    }
}

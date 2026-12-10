namespace WaterTreatmentSystem.Infrastructure
{
    /// <summary>إعدادات عامة للتطبيق من قسم "App" في appsettings.json.</summary>
    public sealed class AppOptions
    {
        public const string Section = "App";

        /// <summary>رمز العملة المعروض بجانب تكاليف الصيانة.</summary>
        public string CurrencySymbol { get; set; } = "ل.س";

        /// <summary>عدد الأيام قبل موعد التبديل الذي يُعتبر فيه الفلتر "قريب الانتهاء".</summary>
        public int ComponentWarningDays { get; set; } = 14;
    }
}

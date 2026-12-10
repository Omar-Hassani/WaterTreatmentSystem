namespace WaterTreatmentSystem.Models
{
    /// <summary>قائمة أنواع الأنظمة المسموح بها (Whitelist) مع أسمائها المعروضة.</summary>
    public static class PlantTypes
    {
        public const string RO = "RO";
        public const string UF = "UF";
        public const string Nano = "Nano";

        /// <summary>يُستخدم في [RegularExpression] للتحقق من القيمة على الخادم.</summary>
        public const string ValidationPattern = "^(RO|UF|Nano)$";

        public static readonly IReadOnlyList<(string Value, string Label)> All = new[]
        {
            (RO, "RO - تناضح عكسي (Reverse Osmosis)"),
            (UF, "UF - ترشيح فائق (Ultrafiltration)"),
            (Nano, "NF - نانو فلترة (Nanofiltration)")
        };

        public static string ShortLabel(string? type) => type switch
        {
            RO => "RO",
            UF => "UF",
            Nano => "NF",
            _ => type ?? "-"
        };
    }
}

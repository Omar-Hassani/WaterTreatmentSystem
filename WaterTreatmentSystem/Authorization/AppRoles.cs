namespace WaterTreatmentSystem.Authorization
{
    /// <summary>أدوار النظام الثابتة.</summary>
    public static class AppRoles
    {
        public const string Admin = "Admin";
        public const string Engineer = "Engineer";
        public const string Technician = "Technician";

        public static readonly string[] All = { Admin, Engineer, Technician };

        public static string DisplayName(string? role) => role switch
        {
            Admin => "مدير النظام",
            Engineer => "مهندس",
            Technician => "فني",
            _ => "بدون دور"
        };
    }

    /// <summary>
    /// سياسات الصلاحيات. أي مستخدم مسجّل يمكنه العرض فقط (سياسة Fallback)،
    /// وكل عملية كتابة محمية بسياسة صريحة.
    /// </summary>
    public static class AppPolicies
    {
        /// <summary>إضافة/تعديل/حذف المحطات وإدارة المستخدمين.</summary>
        public const string ManagePlants = nameof(ManagePlants);

        /// <summary>تعديل وحذف السجلات الفنية وربط الفلاتر.</summary>
        public const string EditRecords = nameof(EditRecords);

        /// <summary>تدوين تحليل مخبري أو أمر صيانة جديد.</summary>
        public const string AddRecords = nameof(AddRecords);

        /// <summary>إدارة حسابات المستخدمين.</summary>
        public const string ManageUsers = nameof(ManageUsers);
    }
}

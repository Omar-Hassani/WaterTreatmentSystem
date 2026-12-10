# 💧 WaterTreatmentSystem

An advanced, industrial-grade web management platform designed specifically for **RO (Reverse Osmosis)** and **UF (Ultrafiltration)** water treatment plants. This platform effectively bridges the gap between chemical engineering processes and modern software automation.

The system empowers chemical engineers, plant managers, and maintenance technicians to monitor critical water parameters, log laboratory analytics, and track maintenance operations from a unified dashboard, while fully complying with **ISO 9001 Quality Management Standards**.

---

## 🚀 Key Capabilities

### 🧪 1. Water Quality & Laboratory Analytics
* **Parameter Logging:** Track physical and chemical parameters such as TDS, pH, conductivity, and flow rates.
* **Trend Monitoring:** Keep historical records of raw water versus product water quality to detect membrane degradation or fouling early.

### 🛠️ 2. Smart Maintenance Logs (Dual-Currency Supported)
* **Technical Maintenance Tracking:** Document all preventive, routine, and emergency maintenance actions taken at the station.
* **Dual-Currency Budgeting:** Built-in support for multiple currencies (**USD $** & **SYR ل.س**), allowing plant operators to choose their billing and cost tracking dynamically for parts or local labor.

### 📉 3. ISO 9001 Quality Control
* Designed with traceability and structure to ensure operational data logs meet rigorous international quality management requirements.

---

## 💻 Tech Stack

* **Framework:** ASP.NET Core MVC on **.NET 10 (LTS)**
* **Database:** SQL Server + Entity Framework Core (Code-First Migrations)
* **Security:** ASP.NET Core Identity with role-based authorization (Admin / Engineer / Technician)
* **Front-End:** Bootstrap 5.3 RTL, Bootstrap Icons, IBM Plex Sans Arabic — all served locally
* **Tests:** xUnit integration tests (`WaterTreatmentSystem.Tests`)

---

# نظام إدارة محطات معالجة وتحلية المياه

تطبيق ASP.NET Core MVC (‏.NET 10 LTS) لمتابعة محطات المعالجة: التحاليل المخبرية (TDS، pH، العكارة)، وصلاحية الفلاتر والأغشية، وسجل الصيانة، مع صلاحيات حسب الدور.

## التشغيل لأول مرة

لا تُحفظ كلمات المرور ونصوص الاتصال داخل ملفات المشروع. في بيئة التطوير تُحفظ في **User Secrets** على جهازك:

```powershell
cd WaterTreatmentSystem

# 1) نص الاتصال بقاعدة البيانات
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=WaterTreatmentSystem_DB;Trusted_Connection=True;TrustServerCertificate=True"

# 2) حساب المدير الأول (يُنشأ تلقائياً عند التشغيل إذا لم يوجد أي مدير)
dotnet user-secrets set "SeedAdmin:Email" "admin@example.com"
dotnet user-secrets set "SeedAdmin:Password" "كلمة-مرور-قوية-10-أحرف-على-الأقل1"

# 3) (اختياري) بيانات تجريبية للعرض — قاعدة فارغة فقط
dotnet user-secrets set "Seed:DemoData" "true"

dotnet run
```

في بيئة التطوير تُطبَّق الـ Migrations تلقائياً (`Database:AutoMigrate = true`).

## الأدوار والصلاحيات

| الدور | الصلاحيات |
|---|---|
| **مدير النظام** (Admin) | كل شيء: إضافة/تعديل/حذف المحطات وإدارة المستخدمين |
| **مهندس** (Engineer) | إضافة وتعديل وحذف التحاليل والفلاتر وأوامر الصيانة |
| **فني** (Technician) | العرض، تسجيل عينة أو أمر صيانة جديد، وتسجيل تبديل فلتر |

التسجيل العام مغلق. المدير ينشئ الحسابات من صفحة **المستخدمون والصلاحيات**.

## النشر على الإنتاج

استخدم متغيرات البيئة بدل User Secrets:

```
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection=...
SeedAdmin__Email=...        (لأول تشغيل فقط، ثم احذفه)
SeedAdmin__Password=...     (لأول تشغيل فقط، ثم احذفه)
```

طبّق الـ Migrations يدوياً قبل النشر: `dotnet ef database update`، أو فعّل `Database__AutoMigrate=true`.

- يجب تشغيل الموقع عبر **HTTPS** (كوكيز الجلسة تحمل خاصية Secure في الإنتاج).
- عيّن `AllowedHosts` إلى اسم النطاق الفعلي بدل `*`.
- استخدم حساب SQL مخصصاً بصلاحيات `db_datareader` و`db_datawriter` و`db_ddladmin` فقط، وليس `sa`.

## الإعدادات (appsettings.json)

| المفتاح | الافتراضي | الوصف |
|---|---|---|
| `App:CurrencySymbol` | `ل.س` | رمز العملة في تكاليف الصيانة |
| `App:ComponentWarningDays` | `14` | عدد الأيام قبل انتهاء الفلتر لإظهار تنبيه "قريب الانتهاء" |
| `RateLimiting:LoginPermitPerMinute` | `10` | أقصى عدد محاولات دخول في الدقيقة لكل عنوان IP |

## الاختبارات

```powershell
dotnet test
```

يتضمن مشروع `WaterTreatmentSystem.Tests` اختبارات أمنية (المصادقة، الصلاحيات، CSRF، Over-posting، XSS، قفل الحساب، التحقق من المدخلات) واختبارات للحسابات الهندسية. تعمل كلها على قاعدة بيانات في الذاكرة ولا تحتاج SQL Server.

## الحماية المطبّقة

- كل الصفحات تتطلب تسجيل الدخول (Fallback policy)، وصلاحيات منفصلة لكل عملية كتابة
- قفل الحساب بعد 5 محاولات فاشلة لمدة 15 دقيقة، وحد لمعدل محاولات الدخول لكل IP
- رسالة خطأ موحّدة عند الدخول (لا تكشف وجود البريد)، وحماية من Open Redirect
- التحقق من رمز CSRF تلقائياً على كل طلب POST
- حماية من Over-posting: عند التعديل تُحدَّث الحقول المسموح بها فقط، ولا يمكن نقل سجل إلى محطة أخرى
- ترويسات أمان: CSP صارمة (لا سكربتات مضمّنة)، X-Frame-Options، nosniff، Referrer-Policy، Permissions-Policy
- كوكيز HttpOnly + SameSite + Secure، وإنهاء جلسات المستخدم فور تعطيله أو تغيير صلاحيته (خلال دقيقة)
- كل المكتبات محلية ومحدّثة (Bootstrap 5.3، jQuery 3.8، jQuery Validation 1.22)

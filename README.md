<div align="center">

<img src="WaterTreatmentSystem/wwwroot/favicon.svg" width="88" alt="Logo" />

# Water Treatment System

### نظام إدارة ومراقبة محطات معالجة وتحلية المياه

A web platform for managing **RO / UF / NF** water treatment plants: laboratory water-quality analysis, filter and membrane lifetime tracking, and maintenance logs, with role-based access for engineers and technicians.

[![.NET](https://img.shields.io/badge/.NET-10%20LTS-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-5C2D91?logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core-CC2927?logo=microsoftsqlserver&logoColor=white)](https://learn.microsoft.com/ef/core/)
[![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3%20RTL-7952B3?logo=bootstrap&logoColor=white)](https://getbootstrap.com/)
[![Tests](https://img.shields.io/badge/tests-48%20passing-2ea44f?logo=xunit&logoColor=white)](#-tests)
[![UI](https://img.shields.io/badge/UI-Arabic%20RTL-0b6e99)](#-screenshots)

<br />

<img src="docs/screenshots/dashboard.png" alt="Dashboard" width="100%" />

</div>

---

## 📑 Contents

- [Features](#-features)
- [Screenshots](#-screenshots)
- [Roles & Permissions](#-roles--permissions)
- [Tech Stack](#-tech-stack)
- [Getting Started](#-getting-started)
- [Configuration](#%EF%B8%8F-configuration)
- [Security](#-security)
- [Tests](#-tests)
- [Project Structure](#-project-structure)

---

## ✨ Features

<table>
<tr>
<td width="50%" valign="top">

### 📊 Operations Dashboard
- KPIs across all plants: total capacity, quality compliance rate, expired filters, monthly maintenance cost
- **Action alerts**: off-spec water quality and filters that are expired or due soon, each linked straight to the affected plant
- Latest lab analyses and maintenance work at a glance

</td>
<td width="50%" valign="top">

### 🧪 Water Quality Lab
- Record **TDS inlet / outlet, pH and turbidity** for every sample
- Automatic **salt rejection rate** calculation
- Compliance check against drinking-water limits (TDS ≤ 500 ppm, pH 6.5–8.5, turbidity ≤ 1 NTU), with out-of-range values highlighted
- **Live preview** of the result while the sample is being entered

</td>
</tr>
<tr>
<td valign="top">

### 🔧 Filters & Membranes
- Track the lifetime of every cartridge, carbon filter, membrane or UV lamp
- Next replacement date, remaining days and a visual **life-used bar**
- Sorted by urgency, with expiry warnings ahead of time
- **One-click "replaced today"** to reset the counter

</td>
<td valign="top">

### 📒 Maintenance Log
- Preventive and corrective maintenance history per plant
- Cost tracking with a configurable currency (default `ل.س`)
- Responsible technician and a full description of the work

</td>
</tr>
<tr>
<td valign="top">

### 👥 Users & Roles
- Public registration is closed: the admin creates every account
- Three roles: **Admin, Engineer, Technician**
- Change roles, disable accounts, reset passwords; sessions are revoked immediately

</td>
<td valign="top">

### 🎨 Modern Arabic UI
- Fully **RTL** interface using the IBM Plex Sans Arabic font
- Responsive on phones, tablets and desktops
- Search and filter plants by name, location, system type and status
- Print-friendly plant pages

</td>
</tr>
</table>

---

## 📸 Screenshots

<table>
<tr>
<td colspan="2" align="center"><b>Sign in</b><br /><img src="docs/screenshots/login.png" alt="Login" /></td>
</tr>
<tr>
<td width="50%" align="center"><b>Plants</b><br /><img src="docs/screenshots/plants.png" alt="Plants list" /></td>
<td width="50%" align="center"><b>Lab analyses</b><br /><img src="docs/screenshots/plant-quality.png" alt="Plant lab analyses" /></td>
</tr>
<tr>
<td align="center"><b>Filters & membranes</b><br /><img src="docs/screenshots/plant-components.png" alt="Filters and membranes" /></td>
<td align="center"><b>Maintenance log</b><br /><img src="docs/screenshots/plant-maintenance.png" alt="Maintenance log" /></td>
</tr>
<tr>
<td align="center"><b>New lab sample, with live compliance check</b><br /><img src="docs/screenshots/lab-analysis.png" alt="New lab analysis" /></td>
<td align="center"><b>Users & permissions</b><br /><img src="docs/screenshots/users.png" alt="User management" /></td>
</tr>
</table>

<h3 align="center">📱 Mobile</h3>

<p align="center">
  <img src="docs/screenshots/mobile-dashboard.png" width="30%" alt="Mobile dashboard" />
  &nbsp;
  <img src="docs/screenshots/mobile-plant.png" width="30%" alt="Mobile plant page" />
  &nbsp;
  <img src="docs/screenshots/mobile-menu.png" width="30%" alt="Mobile menu" />
</p>

---

## 🔐 Roles & Permissions

| Action | 🛡️ Admin | 🧑‍🔬 Engineer | 🧑‍🔧 Technician |
|---|:---:|:---:|:---:|
| View dashboard, plants and records | ✅ | ✅ | ✅ |
| Add lab analysis / maintenance order | ✅ | ✅ | ✅ |
| Mark a filter as replaced | ✅ | ✅ | ✅ |
| Link filters, edit and delete records | ✅ | ✅ | ❌ |
| Add, edit and delete plants | ✅ | ❌ | ❌ |
| Manage users and roles | ✅ | ❌ | ❌ |

Buttons a user isn't allowed to use are hidden in the UI, and every action is also enforced on the server.

---

## 💻 Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC on **.NET 10 (LTS)** |
| Data | SQL Server · Entity Framework Core 10 (code-first migrations) |
| Identity | ASP.NET Core Identity with role-based authorization policies |
| Front end | Razor views · Bootstrap 5.3 RTL · Bootstrap Icons · jQuery Validation |
| Typography | IBM Plex Sans Arabic (self-hosted) |
| Tests | xUnit · `WebApplicationFactory` · EF Core InMemory |

All client libraries and fonts are served locally, so the app works on isolated plant networks with no internet access.

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server (Express, Developer or LocalDB)
- *Optional:* Visual Studio 2026 (v18+) or VS Code

### Setup

```powershell
git clone https://github.com/Omar-Hassani/WaterTreatmentSystem.git
cd WaterTreatmentSystem/WaterTreatmentSystem
```

Secrets are **never stored in the repository**. During development, keep them in .NET User Secrets:

```powershell
# Database connection
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=WaterTreatmentSystem_DB;Trusted_Connection=True;TrustServerCertificate=True"

# First administrator, created automatically at startup if no admin exists
dotnet user-secrets set "SeedAdmin:Email" "admin@example.com"
dotnet user-secrets set "SeedAdmin:Password" "<strong-password>"

# Optional: sample plants and data for an empty database
dotnet user-secrets set "Seed:DemoData" "true"
```

> **Password policy:** at least 10 characters, including a digit and a lowercase letter.

Run it:

```powershell
dotnet run
```

Open **http://localhost:5096** and sign in with the admin account. In development, migrations are applied automatically.

### Production

Use environment variables instead of user secrets:

```
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection=...
SeedAdmin__Email=...       # first run only, then remove
SeedAdmin__Password=...    # first run only, then remove
```

- Apply migrations before deploying (`dotnet ef database update`), or set `Database__AutoMigrate=true`.
- Serve over **HTTPS**: authentication cookies are `Secure` in production.
- Set `AllowedHosts` to your real domain instead of `*`.
- Use a dedicated SQL login with only the permissions it needs, never `sa`.

---

## ⚙️ Configuration

| Key | Default | Description |
|---|---|---|
| `App:CurrencySymbol` | `ل.س` | Currency shown next to maintenance costs |
| `App:ComponentWarningDays` | `14` | Days before expiry at which a filter is flagged as "due soon" |
| `RateLimiting:LoginPermitPerMinute` | `10` | Maximum login attempts per minute per IP address |
| `Database:AutoMigrate` | `false` (`true` in development) | Apply EF Core migrations at startup |
| `Seed:DemoData` | `false` | Seed sample data into an empty database |

---

## 🛡️ Security

| Area | Protection |
|---|---|
| Authentication | Every page requires sign-in (fallback policy); public registration disabled |
| Authorization | Separate policies for viewing, adding, editing and administration |
| Brute force | Account lockout after 5 failed attempts (15 min) plus per-IP rate limiting |
| User enumeration | One generic message for an unknown email and a wrong password |
| CSRF | Anti-forgery tokens validated automatically on every POST |
| Over-posting / IDOR | Edits only update whitelisted fields; records cannot be moved to another plant |
| XSS | Razor output encoding plus a strict Content Security Policy with no inline scripts |
| Headers | `CSP`, `X-Frame-Options: DENY`, `nosniff`, `Referrer-Policy`, `Permissions-Policy` |
| Sessions | `HttpOnly` / `SameSite` / `Secure` cookies; sessions revoked within a minute of disabling a user or changing their role |
| Open redirect | `ReturnUrl` restricted to local URLs |
| Input validation | Ranges, maximum lengths, allowed plant types and no future dates, checked on both client and server |
| Secrets | No credentials in source control |

---

## 🧪 Tests

```powershell
dotnet test
```

**48 automated tests** run fully in memory, with no SQL Server needed:

- **Security:** anonymous access, role restrictions, CSRF, over-posting, open redirect, account lockout, stored XSS, SQL injection attempts
- **Validation:** invalid input, negative lifetimes, unknown plants (404)
- **Domain:** salt rejection rate, compliance limits, filter lifetime calculations

---

## 📁 Project Structure

```
WaterTreatmentSystem/
├── WaterTreatmentSystem/              # Web application
│   ├── Authorization/                 # Roles and policies
│   ├── Controllers/                   # Plants, WaterQuality, Components, Maintenance, Users, Account, Home
│   ├── Data/                          # DbContext, migrations, database seeding
│   ├── Infrastructure/                # Security headers, options, Arabic Identity errors
│   ├── Models/                        # Entities and view models
│   ├── Views/                         # Razor views (Arabic RTL)
│   └── wwwroot/                       # CSS design system, JS, local libraries and fonts
├── WaterTreatmentSystem.Tests/        # xUnit integration and domain tests
└── docs/screenshots/                  # Images used in this README
```

---

<div align="center">

Built with ❤️ for water treatment engineers · صُنع لمهندسي معالجة المياه

</div>

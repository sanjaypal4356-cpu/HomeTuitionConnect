# Script to compile Project Report Source Code (35 Pages)
$ErrorActionPreference = "Stop"

$pages = @(
    @{
        Page = 1
        Module = "Module 1: System Infrastructure & Database Configuration"
        File = "Program.cs"
        Desc = "Application Entry Point, Dependency Injection, SQLite Service Registration & Cookie Middleware Pipeline"
        Code = (Get-Content "Program.cs" | Select-Object -Index (0..59)) -join "`r`n"
        Lang = "csharp"
        Notes = "Configures Cookie Authentication, registers SQLite DatabaseHelper as Singleton and Repositories as Scoped dependencies. Invokes DbInitializer during startup."
    },
    @{
        Page = 2
        Module = "Module 1: System Infrastructure & Database Configuration"
        File = "Data/DatabaseHelper.cs (Part 1)"
        Desc = "Database Abstraction Interface and Connection Management with Foreign Key Constraints"
        Code = (Get-Content "Data\DatabaseHelper.cs" | Select-Object -Index (0..74)) -join "`r`n"
        Lang = "csharp"
        Notes = "Manages SQLite connections, ensures PRAGMA foreign_keys = ON is enforced for every connection, and executes non-query commands."
    },
    @{
        Page = 3
        Module = "Module 1: System Infrastructure & Database Configuration"
        File = "Data/DatabaseHelper.cs (Part 2)"
        Desc = "Asynchronous Query Handlers, Scalar Execution, and Dynamic Parameter Mapping"
        Code = (Get-Content "Data\DatabaseHelper.cs" | Select-Object -Index (75..152)) -join "`r`n"
        Lang = "csharp"
        Notes = "Provides async wrappers for ExecuteScalar, generic QueryAsync with row-mapping delegates, and handles SQLite parameter reflection."
    },
    @{
        Page = 4
        Module = "Module 1: System Infrastructure & Database Configuration"
        File = "Data/DbInitializer.cs (Part 1)"
        Desc = "Relational DDL Schema Initialization - Users, Parents, and Teachers Tables"
        Code = (Get-Content "Data\DbInitializer.cs" | Select-Object -Index (0..76)) -join "`r`n"
        Lang = "csharp"
        Notes = "Creates Users table with Role check constraint ('Parent', 'Teacher', 'Admin'), Parents table, and Teachers table with cascading foreign keys."
    },
    @{
        Page = 5
        Module = "Module 1: System Infrastructure & Database Configuration"
        File = "Data/DbInitializer.cs (Part 2)"
        Desc = "Relational DDL Schema Initialization - TuitionQueries and Applications Tables with Composite Constraints"
        Code = (Get-Content "Data\DbInitializer.cs" | Select-Object -Index (77..154)) -join "`r`n"
        Lang = "csharp"
        Notes = "Creates TuitionQueries with Status enum check, and Applications with UNIQUE(QueryID, TeacherID) preventing duplicate tutor bids."
    },
    @{
        Page = 6
        Module = "Module 1: System Infrastructure & Database Configuration"
        File = "Data/DbInitializer.cs (Part 3)"
        Desc = "Database Seeding Routine - BCrypt Password Hashing and Seed Evaluation Records"
        Code = (Get-Content "Data\DbInitializer.cs" | Select-Object -Index (155..240)) -join "`r`n"
        Lang = "csharp"
        Notes = "Seeds default administrator account (admin@hometuition.com), verified sample tutors, sample parents, and active tuition queries."
    },
    @{
        Page = 7
        Module = "Module 2: Domain Entities & Data Transfer Objects"
        File = "Models/User.cs, Models/Parent.cs, Models/Teacher.cs"
        Desc = "Core Domain Entity Classes for User Identity and Specialized Profiles"
        Code = ((Get-Content "Models\User.cs") + "" + (Get-Content "Models\Parent.cs") + "" + (Get-Content "Models\Teacher.cs")) -join "`r`n"
        Lang = "csharp"
        Notes = "Defines the core relational entities matching the SQLite schema with strong typing for User, Parent, and Teacher profile models."
    },
    @{
        Page = 8
        Module = "Module 2: Domain Entities & Data Transfer Objects"
        File = "Models/TuitionQuery.cs, Models/Application.cs, Models/ErrorViewModel.cs"
        Desc = "Tuition Query Postings, Teacher Application Bids, and Error Representation Models"
        Code = ((Get-Content "Models\TuitionQuery.cs") + "" + (Get-Content "Models\Application.cs") + "" + (Get-Content "Models\ErrorViewModel.cs")) -join "`r`n"
        Lang = "csharp"
        Notes = "Models tuition requirement attributes (budget, class, subject), tutor applications, and request tracing models."
    },
    @{
        Page = 9
        Module = "Module 2: Domain Entities & Data Transfer Objects"
        File = "Models/ViewModels/RegisterViewModel.cs"
        Desc = "User Registration ViewModel with Declarative DataAnnotations and Role-Specific Validation"
        Code = (Get-Content "Models\ViewModels\RegisterViewModel.cs" | Select-Object -Index (0..93)) -join "`r`n"
        Lang = "csharp"
        Notes = "Enforces rigorous validation rules: Phone regex, Email format, Password confirmation match, and dynamic Parent/Teacher required properties."
    },
    @{
        Page = 10
        Module = "Module 2: Domain Entities & Data Transfer Objects"
        File = "Models/ViewModels/LoginViewModel.cs, LandingPageViewModel.cs, ApplyQueryViewModel.cs"
        Desc = "Authentication Credentials, Platform Metric Aggregation, and Teacher Proposal ViewModels"
        Code = ((Get-Content "Models\ViewModels\LoginViewModel.cs") + "" + (Get-Content "Models\ViewModels\LandingPageViewModel.cs") + "" + (Get-Content "Models\ViewModels\ApplyQueryViewModel.cs")) -join "`r`n"
        Lang = "csharp"
        Notes = "DTOs transferring data between controllers and views for authentication, landing metrics, and pitch submission."
    },
    @{
        Page = 11
        Module = "Module 2: Domain Entities & Data Transfer Objects"
        File = "Models/ViewModels/PostQueryViewModel.cs, ParentDashboardViewModel.cs"
        Desc = "Tuition Posting Form Validation and Parent Dashboard Composite Summary"
        Code = ((Get-Content "Models\ViewModels\PostQueryViewModel.cs") + "" + (Get-Content "Models\ViewModels\ParentDashboardViewModel.cs")) -join "`r`n"
        Lang = "csharp"
        Notes = "Encapsulates query submission validation parameters (Budget range, Class levels) and parent dashboard metrics."
    },
    @{
        Page = 12
        Module = "Module 2: Domain Entities & Data Transfer Objects"
        File = "Models/ViewModels/TeacherDashboardViewModel.cs, TeacherProfileViewModel.cs"
        Desc = "Teacher Portal Feed Filters, Application Tracker, and Profile Customization Models"
        Code = ((Get-Content "Models\ViewModels\TeacherDashboardViewModel.cs") + "" + (Get-Content "Models\ViewModels\TeacherProfileViewModel.cs")) -join "`r`n"
        Lang = "csharp"
        Notes = "Powers the tutor dashboard with search filter criteria and manages editable teacher professional profiles."
    },
    @{
        Page = 13
        Module = "Module 3: Data Access Layer & Repositories"
        File = "Repositories/IUserRepository.cs & Repositories/UserRepository.cs (Part 1)"
        Desc = "User Repository Contract and Lookup Logic by Email and Unique Identifier"
        Code = ((Get-Content "Repositories\IUserRepository.cs") + "`r`n// --- Implementation ---`r`n" + (Get-Content "Repositories\UserRepository.cs" | Select-Object -Index (0..55))) -join "`r`n"
        Lang = "csharp"
        Notes = "Defines interface methods for user identity and implements parameterized SQL queries preventing SQL Injection."
    },
    @{
        Page = 14
        Module = "Module 3: Data Access Layer & Repositories"
        File = "Repositories/UserRepository.cs (Part 2)"
        Desc = "Atomic Transactional User Registration with BCrypt Password Hashing and Dual-Table Insertion"
        Code = (Get-Content "Repositories\UserRepository.cs" | Select-Object -Index (56..135)) -join "`r`n"
        Lang = "csharp"
        Notes = "Executes an atomic transaction that registers a User, hashes the password via BCrypt, and creates the corresponding Parent or Teacher record."
    },
    @{
        Page = 15
        Module = "Module 3: Data Access Layer & Repositories"
        File = "Repositories/UserRepository.cs (Part 3)"
        Desc = "Teacher Profile Retrieval, Profile Updates, and Cascade Account Deletion"
        Code = (Get-Content "Repositories\UserRepository.cs" | Select-Object -Index (136..220)) -join "`r`n"
        Lang = "csharp"
        Notes = "Performs SQL joins across Users and Teachers tables for profile editing, and handles administrative account deletion."
    },
    @{
        Page = 16
        Module = "Module 3: Data Access Layer & Repositories"
        File = "Repositories/ITuitionQueryRepository.cs & TuitionQueryRepository.cs (Part 1)"
        Desc = "Tuition Query Contract, Creation Logic, and Comprehensive Query Detail Fetching"
        Code = ((Get-Content "Repositories\ITuitionQueryRepository.cs") + "`r`n// --- Implementation ---`r`n" + (Get-Content "Repositories\TuitionQueryRepository.cs" | Select-Object -Index (0..60))) -join "`r`n"
        Lang = "csharp"
        Notes = "Implements CreateQueryAsync and GetQueryByIdAsync with relational joins fetching parent contact details."
    },
    @{
        Page = 17
        Module = "Module 3: Data Access Layer & Repositories"
        File = "Repositories/TuitionQueryRepository.cs (Part 2)"
        Desc = "Multi-Criteria Dynamic Search Engine for Tuition Requirements"
        Code = (Get-Content "Repositories\TuitionQueryRepository.cs" | Select-Object -Index (61..145)) -join "`r`n"
        Lang = "csharp"
        Notes = "Builds dynamic WHERE clauses in SQLite to filter open queries by class, subject, and geographic location."
    },
    @{
        Page = 18
        Module = "Module 3: Data Access Layer & Repositories"
        File = "Repositories/TuitionQueryRepository.cs (Part 3)"
        Desc = "Parent Query Listings, Status Transitions (Open/Assigned/Closed), and Counter Queries"
        Code = (Get-Content "Repositories\TuitionQueryRepository.cs" | Select-Object -Index (146..225)) -join "`r`n"
        Lang = "csharp"
        Notes = "Handles lifecycle transitions of tuition queries and aggregates real-time metrics for parent dashboards."
    },
    @{
        Page = 19
        Module = "Module 3: Data Access Layer & Repositories"
        File = "Repositories/IApplicationRepository.cs & ApplicationRepository.cs (Part 1)"
        Desc = "Application Repository Contract, Submission Engine, and Applicant Retrieval"
        Code = ((Get-Content "Repositories\IApplicationRepository.cs") + "`r`n// --- Implementation ---`r`n" + (Get-Content "Repositories\ApplicationRepository.cs" | Select-Object -Index (0..65))) -join "`r`n"
        Lang = "csharp"
        Notes = "Enforces application rules, prevents duplicate applications by the same tutor, and queries applicants for parents."
    },
    @{
        Page = 20
        Module = "Module 3: Data Access Layer & Repositories"
        File = "Repositories/ApplicationRepository.cs (Part 2) & Repositories/AdminRepository.cs"
        Desc = "Atomic Tutor Acceptance Transaction and Admin Platform Metrics Aggregation"
        Code = ((Get-Content "Repositories\ApplicationRepository.cs" | Select-Object -Index (113..175)) + "`r`n// --- Admin Analytics Repository ---`r`n" + (Get-Content "Repositories\AdminRepository.cs" | Select-Object -Index (0..45))) -join "`r`n"
        Lang = "csharp"
        Notes = "Performs transactional acceptance: assigns tutor, marks query 'Assigned', rejects competing applicants, and computes admin platform counts."
    },
    @{
        Page = 21
        Module = "Module 4: Business Logic & Controllers"
        File = "Controllers/AccountController.cs (Part 1)"
        Desc = "Authentication Controller - Secure Login Action and Claims Identity Cookie Generation"
        Code = (Get-Content "Controllers\AccountController.cs" | Select-Object -Index (0..74)) -join "`r`n"
        Lang = "csharp"
        Notes = "Handles GET/POST login, verifies BCrypt password hash, constructs ClaimsPrincipal, and creates persistent authentication cookie."
    },
    @{
        Page = 22
        Module = "Module 4: Business Logic & Controllers"
        File = "Controllers/AccountController.cs (Part 2)"
        Desc = "Registration Controller - User Onboarding, Role-Based Routing, and Session Sign-Out"
        Code = (Get-Content "Controllers\AccountController.cs" | Select-Object -Index (75..140)) -join "`r`n"
        Lang = "csharp"
        Notes = "Validates registration requests, checks email uniqueness, and routes users to appropriate dashboards based on role."
    },
    @{
        Page = 23
        Module = "Module 4: Business Logic & Controllers"
        File = "Controllers/ParentController.cs (Part 1)"
        Desc = "Parent Portal Controller - Role Authorization and Query Dashboard Aggregation"
        Code = (Get-Content "Controllers\ParentController.cs" | Select-Object -Index (0..78)) -join "`r`n"
        Lang = "csharp"
        Notes = "Guards actions with [Authorize(Roles = 'Parent')], retrieves logged-in parent context, and compiles posted queries and bids."
    },
    @{
        Page = 24
        Module = "Module 4: Business Logic & Controllers"
        File = "Controllers/ParentController.cs (Part 2)"
        Desc = "Parent Actions - Query Creation, Tutor Hiring Acceptance, and Query Closing"
        Code = (Get-Content "Controllers\ParentController.cs" | Select-Object -Index (79..169)) -join "`r`n"
        Lang = "csharp"
        Notes = "Handles tuition posting submission, confirms tutor acceptance via transactional repository, and toggles query closing."
    },
    @{
        Page = 25
        Module = "Module 4: Business Logic & Controllers"
        File = "Controllers/TeacherController.cs (Part 1)"
        Desc = "Teacher Portal Controller - Feed Filtering, Query Browsing, and Application History Tracker"
        Code = (Get-Content "Controllers\TeacherController.cs" | Select-Object -Index (0..70)) -join "`r`n"
        Lang = "csharp"
        Notes = "Filters open requirements matching tutor specializations, displays pending/accepted status, and exposes parent contact upon acceptance."
    },
    @{
        Page = 26
        Module = "Module 4: Business Logic & Controllers"
        File = "Controllers/TeacherController.cs (Part 2)"
        Desc = "Teacher Application Engine - Pitch Proposal Submission and Profile Management"
        Code = (Get-Content "Controllers\TeacherController.cs" | Select-Object -Index (71..165)) -join "`r`n"
        Lang = "csharp"
        Notes = "Validates eligibility to apply, prevents duplicate bids, and allows tutors to update qualifications, subjects, and fees."
    },
    @{
        Page = 27
        Module = "Module 4: Business Logic & Controllers"
        File = "Controllers/AdminController.cs"
        Desc = "System Administration Controller - Platform Oversight, Statistics, and Content Moderation"
        Code = (Get-Content "Controllers\AdminController.cs" | Select-Object -Index (0..74)) -join "`r`n"
        Lang = "csharp"
        Notes = "Guarded with [Authorize(Roles = 'Admin')]. Aggregates platform statistics and enables moderation with safety locks on admin accounts."
    },
    @{
        Page = 28
        Module = "Module 4: Business Logic & Controllers"
        File = "Controllers/HomeController.cs"
        Desc = "Public Portal Controller - Real-time Statistics, Featured Query Feed, and Security Handlers"
        Code = (Get-Content "Controllers\HomeController.cs" | Select-Object -Index (0..67)) -join "`r`n"
        Lang = "csharp"
        Notes = "Serves the responsive landing page with live platform statistics, smart redirects for authenticated users, and handles access denied."
    },
    @{
        Page = 29
        Module = "Module 5: Presentation Layer (Razor Views & Frontend UI)"
        File = "Views/Shared/_Layout.cshtml (Part 1)"
        Desc = "Master Layout Template - Responsive Navigation Bar and Role-Aware Conditional Menus"
        Code = (Get-Content "Views\Shared\_Layout.cshtml" | Select-Object -Index (0..84)) -join "`r`n"
        Lang = "html"
        Notes = "Provides consistent styling with Bootstrap 5, Bootstrap Icons, and dynamically alters navigation based on User.IsInRole."
    },
    @{
        Page = 30
        Module = "Module 5: Presentation Layer (Razor Views & Frontend UI)"
        File = "Views/Shared/_Layout.cshtml (Part 2)"
        Desc = "Master Layout Template - Toast Alerts, User Authentication Pill, and Unified Footer"
        Code = (Get-Content "Views\Shared\_Layout.cshtml" | Select-Object -Index (85..172)) -join "`r`n"
        Lang = "html"
        Notes = "Renders TempData notification toasts (SuccessMessage / ErrorMessage) and standardizes responsive layout scripts."
    },
    @{
        Page = 31
        Module = "Module 5: Presentation Layer (Razor Views & Frontend UI)"
        File = "Views/Account/Login.cshtml"
        Desc = "Authentication Interface - Modern Card-based Login UI with Demo Quick-Fill Credentials"
        Code = (Get-Content "Views\Account\Login.cshtml" | Select-Object -Index (0..81)) -join "`r`n"
        Lang = "html"
        Notes = "Implements AntiForgeryToken protection, floating form fields, and client-side validation triggers."
    },
    @{
        Page = 32
        Module = "Module 5: Presentation Layer (Razor Views & Frontend UI)"
        File = "Views/Account/Register.cshtml"
        Desc = "Registration Interface - Dynamic Role Switcher (Parent vs Teacher) with Form Validation"
        Code = (Get-Content "Views\Account\Register.cshtml" | Select-Object -Index (0..95)) -join "`r`n"
        Lang = "html"
        Notes = "Dynamic UI switching allowing users to register as Parent or Teacher, showing relevant input fields dynamically."
    },
    @{
        Page = 33
        Module = "Module 5: Presentation Layer (Razor Views & Frontend UI)"
        File = "Views/Parent/PostQuery.cshtml"
        Desc = "Parent Portal - Tuition Requirement Creation Form with Subject and Schedule Selectors"
        Code = (Get-Content "Views\Parent\PostQuery.cshtml" | Select-Object -Index (0..91)) -join "`r`n"
        Lang = "html"
        Notes = "Form enabling parents to post tutoring needs with subject selection, class levels, budget input, and timing preferences."
    },
    @{
        Page = 34
        Module = "Module 5: Presentation Layer (Razor Views & Frontend UI)"
        File = "Views/Teacher/Apply.cshtml"
        Desc = "Teacher Portal - Proposal Pitch Submission Form with Requirement Overview"
        Code = (Get-Content "Views\Teacher\Apply.cshtml" | Select-Object -Index (0..84)) -join "`r`n"
        Lang = "html"
        Notes = "Displays the tuition query summary and provides a message area for teachers to submit customized tutoring pitches."
    },
    @{
        Page = 35
        Module = "Module 5: Presentation Layer (Razor Views & Frontend UI)"
        File = "Views/Teacher/Profile.cshtml & System Execution Guidelines"
        Desc = "Teacher Profile Management Interface and Project Report Build Instructions"
        Code = ((Get-Content "Views\Teacher\Profile.cshtml" | Select-Object -Index (0..50)) + "`r`n/*`r`n * ===============================================================`r`n * SYSTEM BUILD & RUN DIRECTIVES (ACADEMIC VERIFICATION)`r`n * ===============================================================`r`n * Framework: .NET 10.0 (ASP.NET Core MVC)`r`n * Database Engine: SQLite (HomeTuitionConnect.db)`r`n * Commands:`r`n *   1. Restore Dependencies: dotnet restore`r`n *   2. Build Project:        dotnet build`r`n *   3. Launch Application:   dotnet run`r`n * Default Admin: admin@hometuition.com / Admin@123`r`n * ===============================================================`r`n */") -join "`r`n"
        Lang = "html"
        Notes = "Provides teacher profile editing UI and concludes the 35-page implementation report with build and execution instructions."
    }
)

Write-Host "Total pages configured: $($pages.Count)"

# 1. Generate Markdown File
$mdContent = @"
# HOME TUITION CONNECT - SYSTEM SOURCE CODE DOCUMENTATION
## BCA 5th Semester Mini Project Report - Code Appendix (35 Pages)

**Project Name:** Home Tuition Connect  
**Architecture:** ASP.NET Core MVC (.NET 10.0) with ADO.NET SQLite and Repository Pattern  
**Language:** C# / Razor (HTML5 / Bootstrap 5)  
**Security:** Cookie-Based Authentication & BCrypt Password Hashing  
**Total Pages:** 35 Pages (Module-Wise Partitioned)

---

### Module Summary & Page Allocation
| Module | Module Name | Page Range | Key Components |
|---|---|---|---|
| **Module 1** | System Infrastructure & Database Configuration | Pages 1 - 6 | Program.cs, DatabaseHelper.cs, DbInitializer.cs |
| **Module 2** | Domain Entities & Data Transfer Objects (DTOs) | Pages 7 - 12 | Models, Entity Classes, ViewModels |
| **Module 3** | Data Access Layer & Repositories | Pages 13 - 20 | UserRepository, TuitionQueryRepository, ApplicationRepository, AdminRepository |
| **Module 4** | Business Logic & Controllers | Pages 21 - 28 | AccountController, ParentController, TeacherController, AdminController, HomeController |
| **Module 5** | Presentation Layer (Razor Views & Frontend UI) | Pages 29 - 35 | _Layout.cshtml, Login, Register, PostQuery, Apply, Profile |

---

"@

foreach ($p in $pages) {
    $mdContent += @"

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>$($p.Module)</span>
    <span style="float: right;"><strong>Page $($p.Page) of 35</strong></span>
  </p>
</div>

### Page $($p.Page) of 35: $($p.File)
- **Module:** $($p.Module)
- **Component Description:** $($p.Desc)
- **Technical Implementation Notes:** $($p.Notes)

````$($p.Lang)
$($p.Code)
````

"@
}

$mdTarget = "Documentation\Project_Report_Source_Code_35_Pages.md"
[System.IO.File]::WriteAllText($mdTarget, $mdContent, [System.Text.Encoding]::UTF8)
Write-Host "Markdown generated at: $mdTarget"

# 2. Generate Word-Ready Printable HTML File
$htmlHeader = @"
<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8" />
<title>Home Tuition Connect - Project Report Source Code Appendix (35 Pages)</title>
<style>
  @page {
    size: A4 portrait;
    margin: 18mm 15mm 18mm 15mm;
    @bottom-center {
      content: "Page " counter(page) " of 35";
    }
  }
  body {
    font-family: 'Segoe UI', Arial, sans-serif;
    color: #222;
    background-color: #f8f9fa;
    margin: 0;
    padding: 20px;
    line-height: 1.35;
  }
  .page {
    background: #fff;
    width: 210mm;
    min-height: 297mm;
    margin: 0 auto 25px auto;
    padding: 18mm 15mm 18mm 15mm;
    box-sizing: border-box;
    box-shadow: 0 4px 15px rgba(0,0,0,0.1);
    position: relative;
    page-break-after: always;
    page-break-inside: avoid;
  }
  @media print {
    body {
      background: none;
      padding: 0;
    }
    .page {
      margin: 0;
      box-shadow: none;
      width: 100%;
      height: 100%;
      padding: 0;
      page-break-after: always;
    }
    .no-print {
      display: none;
    }
  }
  .report-header {
    border-bottom: 2px solid #0d6efd;
    padding-bottom: 6px;
    margin-bottom: 12px;
    display: flex;
    justify-content: space-between;
    align-items: flex-end;
  }
  .report-title {
    font-size: 11pt;
    font-weight: bold;
    color: #0b3d91;
    text-transform: uppercase;
  }
  .page-number-tag {
    font-size: 10pt;
    font-weight: bold;
    color: #0d6efd;
    background: #e7f1ff;
    padding: 2px 10px;
    border-radius: 4px;
    border: 1px solid #b6d4fe;
  }
  .module-tag {
    font-size: 9.5pt;
    font-weight: 600;
    color: #495057;
    margin-bottom: 4px;
  }
  .file-name {
    font-size: 13pt;
    font-weight: 700;
    color: #212529;
    margin-bottom: 4px;
    font-family: Consolas, monospace;
  }
  .file-desc {
    font-size: 9pt;
    color: #555;
    margin-bottom: 10px;
    background: #f1f3f5;
    padding: 6px 10px;
    border-left: 3px solid #0d6efd;
    border-radius: 2px;
  }
  pre {
    background: #fdfdfd;
    border: 1px solid #ced4da;
    border-radius: 4px;
    padding: 10px;
    font-family: 'Consolas', 'Courier New', monospace;
    font-size: 8pt;
    line-height: 1.25;
    color: #1e1e1e;
    overflow: hidden;
    white-space: pre-wrap;
    word-break: break-all;
    margin: 0;
    min-height: 220mm;
  }
  .notes-box {
    margin-top: 8px;
    font-size: 8.5pt;
    color: #333;
    background: #fff8e1;
    border-left: 3px solid #ffb300;
    padding: 4px 8px;
  }
  .instruction-bar {
    max-width: 210mm;
    margin: 0 auto 20px auto;
    background: #d1e7dd;
    border: 1px solid #a3cfbb;
    color: #0f5132;
    padding: 12px 16px;
    border-radius: 6px;
  }
</style>
</head>
<body>

<div class="instruction-bar no-print">
  <strong>Project Report Code Appendix Ready!</strong><br />
  &bull; <strong>To print or save as PDF:</strong> Press <code>Ctrl + P</code>, set Destination to <em>"Save as PDF"</em>, Paper Size to <em>A4</em>, Margins to <em>Default/None</em>.<br />
  &bull; <strong>To import into Microsoft Word:</strong> Right click this HTML file &rarr; <em>Open With &rarr; Microsoft Word</em>, and all 35 pages will appear natively with page breaks!
</div>
"@

$htmlBody = ""
foreach ($p in $pages) {
    # Encode HTML entities
    $encodedCode = [System.Net.WebUtility]::HtmlEncode($p.Code)
    if (-not $encodedCode) {
        $encodedCode = $p.Code -replace '&', '&amp;' -replace '<', '&lt;' -replace '>', '&gt;'
    }
    
    $htmlBody += @"
<div class="page">
  <div class="report-header">
    <div>
      <div class="report-title">BCA 5th Semester Mini Project Report &bull; Source Code Appendix</div>
      <div class="module-tag">$($p.Module)</div>
    </div>
    <div class="page-number-tag">Page $($p.Page) of 35</div>
  </div>
  <div class="file-name">$($p.File)</div>
  <div class="file-desc"><strong>Purpose:</strong> $($p.Desc)</div>
  <pre><code>$encodedCode</code></pre>
  <div class="notes-box"><strong>Evaluation Viva Note:</strong> $($p.Notes)</div>
</div>
"@
}

$htmlFooter = @"
</body>
</html>
"@

$htmlTarget = "Documentation\Project_Report_Source_Code_Printable.html"
[System.IO.File]::WriteAllText($htmlTarget, ($htmlHeader + $htmlBody + $htmlFooter), [System.Text.Encoding]::UTF8)
Write-Host "Printable HTML generated at: $htmlTarget"

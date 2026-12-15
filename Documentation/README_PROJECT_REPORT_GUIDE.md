# HOME TUITION CONNECT - PROJECT REPORT (CODE APPENDIX)
## BCA 5th Semester Mini Project: 35-Page Module-Wise Code Breakdown & Viva Guide

---

### 1. Executive Summary & Architecture Overview
- **Project Title:** Home Tuition Connect
- **Course & Level:** Bachelor of Computer Applications (BCA) - 5th Semester Mini Project
- **Architecture:** ASP.NET Core MVC (.NET 10.0) with Multi-Tier Repository Pattern
- **Database Engine:** Embedded SQLite (`HomeTuitionConnect.db`) with Foreign Key Integrity
- **Authentication & Security:** Cookie-Based Claims Authentication, Anti-Forgery Tokens, and BCrypt Password Hashing
- **Total Code Appendix Length:** **35 Pages (Module-Wise)**

---

### 2. Complete 35-Page Module Allocation Table

| Page | Module | File & Component | Purpose & Academic Description |
|:---:|---|---|---|
| **1** | **Module 1: Infrastructure** | `Program.cs` | Application startup, Dependency Injection lifetimes, Authentication cookies, HTTP pipeline. |
| **2** | **Module 1: Infrastructure** | `Data/DatabaseHelper.cs (Part 1)` | SQLite connection manager, `IDatabaseHelper` contract, enforcement of PRAGMA foreign keys. |
| **3** | **Module 1: Infrastructure** | `Data/DatabaseHelper.cs (Part 2)` | Asynchronous data execution (`ExecuteNonQueryAsync`, `ExecuteScalarAsync`, `QueryAsync`). |
| **4** | **Module 1: Infrastructure** | `Data/DbInitializer.cs (Part 1)` | SQLite DDL table schemas for `Users`, `Parents`, and `Teachers` with constraints. |
| **5** | **Module 1: Infrastructure** | `Data/DbInitializer.cs (Part 2)` | DDL schemas for `TuitionQueries` and `Applications` with cascade deletions. |
| **6** | **Module 1: Infrastructure** | `Data/DbInitializer.cs (Part 3)` | Automated database seeding routine for Admin, sample parents, tutors, and test postings. |
| **7** | **Module 2: Models & DTOs** | `Models/User.cs`, `Parent.cs`, `Teacher.cs` | Relational domain entities representing platform users and specialized profiles. |
| **8** | **Module 2: Models & DTOs** | `Models/TuitionQuery.cs`, `Application.cs`, `ErrorViewModel.cs` | Domain entities for tuition requirements, tutor bid applications, and error tracing. |
| **9** | **Module 2: Models & DTOs** | `Models/ViewModels/RegisterViewModel.cs` | User registration model with declarative DataAnnotations, RegEx validation, and role rules. |
| **10** | **Module 2: Models & DTOs** | `Models/ViewModels/LoginViewModel.cs`, `LandingPageViewModel.cs`, `ApplyQueryViewModel.cs` | Authentication credentials, home page metrics, and tutor proposal pitch models. |
| **11** | **Module 2: Models & DTOs** | `Models/ViewModels/PostQueryViewModel.cs`, `ParentDashboardViewModel.cs` | Parent query posting form model and composite parent dashboard metrics container. |
| **12** | **Module 2: Models & DTOs** | `Models/ViewModels/TeacherDashboardViewModel.cs`, `TeacherProfileViewModel.cs` | Tutor job search feed, application status tracking, and tutor profile models. |
| **13** | **Module 3: Repositories** | `Repositories/IUserRepository.cs` & `UserRepository.cs (Part 1)` | User repository interface and lookup operations by email and unique ID. |
| **14** | **Module 3: Repositories** | `Repositories/UserRepository.cs (Part 2)` | Atomic transaction registration creating `Users` record + `Parents`/`Teachers` profile. |
| **15** | **Module 3: Repositories** | `Repositories/UserRepository.cs (Part 3)` | Relational queries for teacher profile retrieval, profile updates, and cascade deletions. |
| **16** | **Module 3: Repositories** | `Repositories/ITuitionQueryRepository.cs` & `TuitionQueryRepository.cs (Part 1)` | Tuition query repository interface, query creation, and detailed fetch by ID. |
| **17** | **Module 3: Repositories** | `Repositories/TuitionQueryRepository.cs (Part 2)` | Multi-criteria dynamic query filtering by Class, Subject, and Location. |
| **18** | **Module 3: Repositories** | `Repositories/TuitionQueryRepository.cs (Part 3)` | Parent query listings, status lifecycle (`Open` -> `Assigned` -> `Closed`), and counters. |
| **19** | **Module 3: Repositories** | `Repositories/IApplicationRepository.cs` & `ApplicationRepository.cs (Part 1)` | Tutor proposal submission, duplicate bid prevention, and query applicant fetching. |
| **20** | **Module 3: Repositories** | `Repositories/ApplicationRepository.cs (Part 2)` & `AdminRepository.cs` | Atomic tutor acceptance transaction, batch rejection of competitors, and platform metrics. |
| **21** | **Module 4: Controllers** | `Controllers/AccountController.cs (Part 1)` | User login action, BCrypt password hash verification, and cookie claims creation. |
| **22** | **Module 4: Controllers** | `Controllers/AccountController.cs (Part 2)` | User registration endpoint, duplicate email validation, role-based redirection, and logout. |
| **23** | **Module 4: Controllers** | `Controllers/ParentController.cs (Part 1)` | Role-guarded parent dashboard aggregator (`[Authorize(Roles = "Parent")]`). |
| **24** | **Module 4: Controllers** | `Controllers/ParentController.cs (Part 2)` | Posting new tuition requests, accepting tutor applications, and closing queries. |
| **25** | **Module 4: Controllers** | `Controllers/TeacherController.cs (Part 1)` | Role-guarded teacher dashboard (`[Authorize(Roles = "Teacher")]`), feed browsing, and tracking. |
| **26** | **Module 4: Controllers** | `Controllers/TeacherController.cs (Part 2)` | Application submission action with eligibility validation and teacher profile editor. |
| **27** | **Module 4: Controllers** | `Controllers/AdminController.cs` | System administrative oversight (`[Authorize(Roles = "Admin")]`), user and query moderation. |
| **28** | **Module 4: Controllers** | `Controllers/HomeController.cs` | Public portal, dynamic query search redirection, platform statistics, and access denied view. |
| **29** | **Module 5: Views & UI** | `Views/Shared/_Layout.cshtml (Part 1)` | Responsive Bootstrap 5 master template with role-aware dynamic navigation. |
| **30** | **Module 5: Views & UI** | `Views/Shared/_Layout.cshtml (Part 2)` | Notification toast alerts (TempData), authentication status pills, and responsive footer. |
| **31** | **Module 5: Views & UI** | `Views/Account/Login.cshtml` | Modern card-based authentication view with client-side validation and test credentials. |
| **32** | **Module 5: Views & UI** | `Views/Account/Register.cshtml` | Dynamic multi-role registration form toggling Parent vs. Teacher fields. |
| **33** | **Module 5: Views & UI** | `Views/Parent/PostQuery.cshtml` | Tuition requirement submission form with subject, grade level, and budget selectors. |
| **34** | **Module 5: Views & UI** | `Views/Teacher/Apply.cshtml` | Tutor proposal submission view with requirement summary and personalized pitch. |
| **35** | **Module 5: Views & UI** | `Views/Teacher/Profile.cshtml` & Execution Guide | Teacher profile customization UI and project run/build verification directives. |

---

### 3. How to Add This Code to Your Project Report

You have two ready-to-use generated files in the `Documentation/` folder:

#### Option A: Open directly in Microsoft Word (Recommended - Easiest & Pre-Paginated)
1. Navigate to: `c:\Users\SANJAY PAL\Desktop\BCA 5 MINI PROJECT\HomeTuitionConnectMiniProject\Documentation\`
2. Locate `Project_Report_Source_Code_Printable.html`.
3. **Right-click** on `Project_Report_Source_Code_Printable.html` &rarr; **Open with** &rarr; **Microsoft Word**.
4. Microsoft Word will open all 35 pages with exact CSS page breaks, formatted code boxes, academic headers, and page numbers.
5. In Word: Click **File &rarr; Save As &rarr; Word Document (.docx)** or copy-paste directly into your main project report document!

#### Option B: Export as Clean Academic PDF
1. Double-click `Project_Report_Source_Code_Printable.html` to open it in Google Chrome or Microsoft Edge.
2. Press **Ctrl + P** (Print).
3. Set **Destination** to: *Save as PDF*.
4. Set **Paper size** to: *A4*.
5. Set **Margins** to: *Default* (or *None*).
6. Enable *Background graphics*.
7. Click **Save** &rarr; You have an instant 35-page PDF ready for binding or submission!

#### Option C: Copy from Markdown
- Open `Documentation/Project_Report_Source_Code_35_Pages.md`.
- Each page is demarcated with a clear page break tag and academic header for manual copy-pasting.

---

### 4. Key Viva Questions & Technical Explanations

1. **Why was the Repository Pattern used instead of direct Controller-to-DB calls?**
   - *Answer:* The Repository Pattern decouples business logic from data access logic, making the code testable, maintainable, and adhering to the Single Responsibility Principle (SRP).

2. **How does the system ensure data integrity when a user registers or when a tutor is hired?**
   - *Answer:* By using **Atomic Database Transactions** (`conn.BeginTransaction()`). When a user registers, both the `Users` record and the `Parents` or `Teachers` record are inserted within a single transaction. If either insert fails, the transaction rolls back, preventing orphaned records. Similarly, when a tutor is hired, marking the application as `Accepted`, updating the query to `Assigned`, and marking competing bids as `Rejected` all occur within one atomic transaction.

3. **How is security handled for passwords and authentication?**
   - *Answer:* Passwords are never stored in plain text; they are hashed using **BCrypt** with an automatically generated work factor salt (`BCrypt.Net.BCrypt.HashPassword`). Authentication uses **ASP.NET Core Cookie Authentication** with HTTP-Only, SameSite cookies and CSRF protection (`@Html.AntiForgeryToken()` and `[ValidateAntiForgeryToken]`).

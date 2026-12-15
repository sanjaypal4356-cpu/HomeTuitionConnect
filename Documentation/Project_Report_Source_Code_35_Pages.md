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

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 1: System Infrastructure & Database Configuration</span>
    <span style="float: right;"><strong>Page 1 of 35</strong></span>
  </p>
</div>

### Page 1 of 35: Program.cs
- **Module:** Module 1: System Infrastructure & Database Configuration
- **Component Description:** Application Entry Point, Dependency Injection, SQLite Service Registration & Cookie Middleware Pipeline
- **Technical Implementation Notes:** Configures Cookie Authentication, registers SQLite DatabaseHelper as Singleton and Repositories as Scoped dependencies. Invokes DbInitializer during startup.

``csharp
using HomeTuitionConnect.Data;
using HomeTuitionConnect.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register Database and Repositories
builder.Services.AddSingleton<IDatabaseHelper, DatabaseHelper>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITuitionQueryRepository, TuitionQueryRepository>();
builder.Services.AddScoped<IApplicationRepository, ApplicationRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();

// Configure Cookie Authentication & Authorization
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Home/AccessDenied";
        options.LogoutPath = "/Account/Logout";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.Name = "HomeTuitionConnect.Auth";
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Auto-initialize SQLite database schema and seed evaluation data
using (var scope = app.Services.CreateScope())
{
    var dbHelper = scope.ServiceProvider.GetRequiredService<IDatabaseHelper>();
    DbInitializer.Initialize(dbHelper);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 1: System Infrastructure & Database Configuration</span>
    <span style="float: right;"><strong>Page 2 of 35</strong></span>
  </p>
</div>

### Page 2 of 35: Data/DatabaseHelper.cs (Part 1)
- **Module:** Module 1: System Infrastructure & Database Configuration
- **Component Description:** Database Abstraction Interface and Connection Management with Foreign Key Constraints
- **Technical Implementation Notes:** Manages SQLite connections, ensures PRAGMA foreign_keys = ON is enforced for every connection, and executes non-query commands.

``csharp
using System.Data;
using System.Reflection;
using Microsoft.Data.Sqlite;

namespace HomeTuitionConnect.Data
{
    public interface IDatabaseHelper
    {
        string ConnectionString { get; }
        SqliteConnection CreateConnection();
        Task<int> ExecuteNonQueryAsync(string sql, object? parameters = null, SqliteTransaction? transaction = null);
        Task<T?> ExecuteScalarAsync<T>(string sql, object? parameters = null, SqliteTransaction? transaction = null);
        Task<List<T>> QueryAsync<T>(string sql, Func<SqliteDataReader, T> map, object? parameters = null);
        Task<T?> QuerySingleOrDefaultAsync<T>(string sql, Func<SqliteDataReader, T> map, object? parameters = null);
    }

    public class DatabaseHelper : IDatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? "Data Source=HomeTuitionConnect.db;Foreign Keys=True;Cache=Shared;";
        }

        public string ConnectionString => _connectionString;

        public SqliteConnection CreateConnection()
        {
            var connection = new SqliteConnection(_connectionString);
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
                using var pragmaCmd = connection.CreateCommand();
                pragmaCmd.CommandText = "PRAGMA foreign_keys = ON;";
                pragmaCmd.ExecuteNonQuery();
            }
            return connection;
        }

        public async Task<int> ExecuteNonQueryAsync(string sql, object? parameters = null, SqliteTransaction? transaction = null)
        {
            if (transaction != null)
            {
                using var cmd = transaction.Connection!.CreateCommand();
                cmd.Transaction = transaction;
                cmd.CommandText = sql;
                AddParameters(cmd, parameters);
                return await cmd.ExecuteNonQueryAsync();
            }
            else
            {
                using var conn = CreateConnection();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                AddParameters(cmd, parameters);
                return await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<T?> ExecuteScalarAsync<T>(string sql, object? parameters = null, SqliteTransaction? transaction = null)
        {
            if (transaction != null)
            {
                using var cmd = transaction.Connection!.CreateCommand();
                cmd.Transaction = transaction;
                cmd.CommandText = sql;
                AddParameters(cmd, parameters);
                var result = await cmd.ExecuteScalarAsync();
                return ConvertScalar<T>(result);
            }
            else
            {
                using var conn = CreateConnection();
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 1: System Infrastructure & Database Configuration</span>
    <span style="float: right;"><strong>Page 3 of 35</strong></span>
  </p>
</div>

### Page 3 of 35: Data/DatabaseHelper.cs (Part 2)
- **Module:** Module 1: System Infrastructure & Database Configuration
- **Component Description:** Asynchronous Query Handlers, Scalar Execution, and Dynamic Parameter Mapping
- **Technical Implementation Notes:** Provides async wrappers for ExecuteScalar, generic QueryAsync with row-mapping delegates, and handles SQLite parameter reflection.

``csharp
                using var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                AddParameters(cmd, parameters);
                var result = await cmd.ExecuteScalarAsync();
                return ConvertScalar<T>(result);
            }
        }

        public async Task<List<T>> QueryAsync<T>(string sql, Func<SqliteDataReader, T> map, object? parameters = null)
        {
            var results = new List<T>();
            using var conn = CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            AddParameters(cmd, parameters);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                results.Add(map(reader));
            }

            return results;
        }

        public async Task<T?> QuerySingleOrDefaultAsync<T>(string sql, Func<SqliteDataReader, T> map, object? parameters = null)
        {
            using var conn = CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            AddParameters(cmd, parameters);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return map(reader);
            }

            return default;
        }

        private static void AddParameters(SqliteCommand cmd, object? parameters)
        {
            if (parameters == null) return;

            if (parameters is IEnumerable<KeyValuePair<string, object?>> dict)
            {
                foreach (var kvp in dict)
                {
                    var paramName = kvp.Key.StartsWith("@") ? kvp.Key : "@" + kvp.Key;
                    cmd.Parameters.AddWithValue(paramName, kvp.Value ?? DBNull.Value);
                }
                return;
            }

            var properties = parameters.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var prop in properties)
            {
                var value = prop.GetValue(parameters);
                var paramName = "@" + prop.Name;
                cmd.Parameters.AddWithValue(paramName, value ?? DBNull.Value);
            }
        }

        private static T? ConvertScalar<T>(object? value)
        {
            if (value == null || value is DBNull)
            {
                return default;
            }

            var targetType = typeof(T);
            var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            return (T)Convert.ChangeType(value, underlyingType);
        }
    }
}
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 1: System Infrastructure & Database Configuration</span>
    <span style="float: right;"><strong>Page 4 of 35</strong></span>
  </p>
</div>

### Page 4 of 35: Data/DbInitializer.cs (Part 1)
- **Module:** Module 1: System Infrastructure & Database Configuration
- **Component Description:** Relational DDL Schema Initialization - Users, Parents, and Teachers Tables
- **Technical Implementation Notes:** Creates Users table with Role check constraint ('Parent', 'Teacher', 'Admin'), Parents table, and Teachers table with cascading foreign keys.

``csharp
using Microsoft.Data.Sqlite;

namespace HomeTuitionConnect.Data
{
    public static class DbInitializer
    {
        public static void Initialize(IDatabaseHelper dbHelper)
        {
            using var conn = dbHelper.CreateConnection();

            // 1. Create tables
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        UserID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Email TEXT UNIQUE NOT NULL,
                        Password TEXT NOT NULL,
                        Phone TEXT NOT NULL,
                        Role TEXT NOT NULL CHECK (Role IN ('Parent', 'Teacher', 'Admin')),
                        CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                    );

                    CREATE TABLE IF NOT EXISTS Parents (
                        ParentID INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserID INTEGER UNIQUE NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
                        Address TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Teachers (
                        TeacherID INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserID INTEGER UNIQUE NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
                        Qualification TEXT NOT NULL,
                        Subjects TEXT NOT NULL,
                        Experience TEXT NOT NULL,
                        Location TEXT NOT NULL,
                        Fees REAL NOT NULL,
                        Availability TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS TuitionQueries (
                        QueryID INTEGER PRIMARY KEY AUTOINCREMENT,
                        ParentID INTEGER NOT NULL REFERENCES Parents(ParentID) ON DELETE CASCADE,
                        Class TEXT NOT NULL,
                        Subject TEXT NOT NULL,
                        Location TEXT NOT NULL,
                        Budget REAL NOT NULL,
                        PreferredTime TEXT NOT NULL,
                        Description TEXT,
                        Status TEXT NOT NULL DEFAULT 'Open' CHECK (Status IN ('Open', 'Assigned', 'Closed')),
                        DatePosted DATETIME DEFAULT CURRENT_TIMESTAMP
                    );

                    CREATE TABLE IF NOT EXISTS Applications (
                        ApplicationID INTEGER PRIMARY KEY AUTOINCREMENT,
                        QueryID INTEGER NOT NULL REFERENCES TuitionQueries(QueryID) ON DELETE CASCADE,
                        TeacherID INTEGER NOT NULL REFERENCES Teachers(TeacherID) ON DELETE CASCADE,
                        Message TEXT NOT NULL,
                        Status TEXT NOT NULL DEFAULT 'Pending' CHECK (Status IN ('Pending', 'Accepted', 'Rejected')),
                        AppliedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                        UNIQUE(QueryID, TeacherID)
                    );
                ";
                cmd.ExecuteNonQuery();
            }

            // 2. Check if admin exists; if not, seed evaluation data
            using (var checkCmd = conn.CreateCommand())
            {
                checkCmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Role = 'Admin';";
                var adminCount = Convert.ToInt64(checkCmd.ExecuteScalar());
                if (adminCount == 0)
                {
                    SeedData(conn);
                }
            }
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 1: System Infrastructure & Database Configuration</span>
    <span style="float: right;"><strong>Page 5 of 35</strong></span>
  </p>
</div>

### Page 5 of 35: Data/DbInitializer.cs (Part 2)
- **Module:** Module 1: System Infrastructure & Database Configuration
- **Component Description:** Relational DDL Schema Initialization - TuitionQueries and Applications Tables with Composite Constraints
- **Technical Implementation Notes:** Creates TuitionQueries with Status enum check, and Applications with UNIQUE(QueryID, TeacherID) preventing duplicate tutor bids.

``csharp
        }

        private static void SeedData(SqliteConnection conn)
        {
            using var transaction = conn.BeginTransaction();

            try
            {
                // Seed Admin: admin@hometuition.com / Admin@123
                var adminHash = BCrypt.Net.BCrypt.HashPassword("Admin@123");
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO Users (Name, Email, Password, Phone, Role)
                        VALUES ('System Administrator', 'admin@hometuition.com', @pwd, '+91-9999988888', 'Admin');
                    ";
                    cmd.Parameters.AddWithValue("@pwd", adminHash);
                    cmd.ExecuteNonQuery();
                }

                // Seed Sample Parent: parent@hometuition.com / Parent@123
                var parentHash = BCrypt.Net.BCrypt.HashPassword("Parent@123");
                long parentUserId;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO Users (Name, Email, Password, Phone, Role)
                        VALUES ('Rajesh Sharma', 'parent@hometuition.com', @pwd, '+91-9876543210', 'Parent');
                        SELECT last_insert_rowid();
                    ";
                    cmd.Parameters.AddWithValue("@pwd", parentHash);
                    parentUserId = (long)cmd.ExecuteScalar()!;
                }

                long parentId;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO Parents (UserID, Address)
                        VALUES (@userId, 'Flat 402, Sunshine Heights, Sector 14, Gurugram');
                        SELECT last_insert_rowid();
                    ";
                    cmd.Parameters.AddWithValue("@userId", parentUserId);
                    parentId = (long)cmd.ExecuteScalar()!;
                }

                // Seed Sample Teacher 1: priya.maths@hometuition.com / Teacher@123
                var teacher1Hash = BCrypt.Net.BCrypt.HashPassword("Teacher@123");
                long teacher1UserId;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO Users (Name, Email, Password, Phone, Role)
                        VALUES ('Priya Verma', 'priya.maths@hometuition.com', @pwd, '+91-9811223344', 'Teacher');
                        SELECT last_insert_rowid();
                    ";
                    cmd.Parameters.AddWithValue("@pwd", teacher1Hash);
                    teacher1UserId = (long)cmd.ExecuteScalar()!;
                }

                long teacher1Id;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO Teachers (UserID, Qualification, Subjects, Experience, Location, Fees, Availability)
                        VALUES (@userId, 'M.Sc Mathematics, B.Ed', 'Mathematics, Statistics, Algebra', '5 Years', 'Gurugram, Delhi NCR', 8000.00, 'Weekday Evenings (4 PM - 8 PM)');
                        SELECT last_insert_rowid();
                    ";
                    cmd.Parameters.AddWithValue("@userId", teacher1UserId);
                    teacher1Id = (long)cmd.ExecuteScalar()!;
                }

                // Seed Sample Teacher 2: rahul.science@hometuition.com / Teacher@123
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 1: System Infrastructure & Database Configuration</span>
    <span style="float: right;"><strong>Page 6 of 35</strong></span>
  </p>
</div>

### Page 6 of 35: Data/DbInitializer.cs (Part 3)
- **Module:** Module 1: System Infrastructure & Database Configuration
- **Component Description:** Database Seeding Routine - BCrypt Password Hashing and Seed Evaluation Records
- **Technical Implementation Notes:** Seeds default administrator account (admin@hometuition.com), verified sample tutors, sample parents, and active tuition queries.

``csharp
                var teacher2Hash = BCrypt.Net.BCrypt.HashPassword("Teacher@123");
                long teacher2UserId;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO Users (Name, Email, Password, Phone, Role)
                        VALUES ('Rahul Sengupta', 'rahul.science@hometuition.com', @pwd, '+91-9822334455', 'Teacher');
                        SELECT last_insert_rowid();
                    ";
                    cmd.Parameters.AddWithValue("@pwd", teacher2Hash);
                    teacher2UserId = (long)cmd.ExecuteScalar()!;
                }

                long teacher2Id;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO Teachers (UserID, Qualification, Subjects, Experience, Location, Fees, Availability)
                        VALUES (@userId, 'B.Tech, M.Tech (IIT Delhi)', 'Physics, Chemistry, General Science', '4 Years', 'South Delhi, Noida', 9500.00, 'Weekends & Weekday Afternoons');
                        SELECT last_insert_rowid();
                    ";
                    cmd.Parameters.AddWithValue("@userId", teacher2UserId);
                    teacher2Id = (long)cmd.ExecuteScalar()!;
                }

                // Seed 3 Sample Tuition Queries for Parent
                long query1Id;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO TuitionQueries (ParentID, Class, Subject, Location, Budget, PreferredTime, Description, Status)
                        VALUES (@parentId, 'Class 10 (CBSE)', 'Mathematics & Science', 'Sector 14, Gurugram', 8000.00, 'Mon-Wed-Fri, 5:00 PM - 6:30 PM', 'Looking for an experienced home tutor for Class 10 board exam preparation focusing on concepts and regular practice tests.', 'Open');
                        SELECT last_insert_rowid();
                    ";
                    cmd.Parameters.AddWithValue("@parentId", parentId);
                    query1Id = (long)cmd.ExecuteScalar()!;
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO TuitionQueries (ParentID, Class, Subject, Location, Budget, PreferredTime, Description, Status)
                        VALUES (@parentId, 'Class 12 (CBSE)', 'Physics', 'DLF Phase 2, Gurugram', 9500.00, 'Tue-Thu-Sat, 6:00 PM - 7:30 PM', 'Targeting 95%+ in boards and JEE Mains physics foundations. Clear problem-solving methodology required.', 'Open');
                    ";
                    cmd.Parameters.AddWithValue("@parentId", parentId);
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO TuitionQueries (ParentID, Class, Subject, Location, Budget, PreferredTime, Description, Status)
                        VALUES (@parentId, 'Class 8 (ICSE)', 'English & Social Studies', 'Sohna Road, Gurugram', 5500.00, 'Mon-Fri, 4:00 PM - 5:00 PM', 'Patient tutor required for daily homework assistance, grammar improvement, reading habits, and project guidance.', 'Open');
                    ";
                    cmd.Parameters.AddWithValue("@parentId", parentId);
                    cmd.ExecuteNonQuery();
                }

                // Add 1 sample application to Query 1 from Teacher 1 so the Parent dashboard shows an incoming application right away
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO Applications (QueryID, TeacherID, Message, Status)
                        VALUES (@queryId, @teacherId, 'Hello Mr. Sharma, I have 5+ years of experience teaching Class 10 CBSE Math and Science with a 100% first-division record. I live in Sector 14 Gurugram and would love to provide a free demo class.', 'Pending');
                    ";
                    cmd.Parameters.AddWithValue("@queryId", query1Id);
                    cmd.Parameters.AddWithValue("@teacherId", teacher1Id);
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 2: Domain Entities & Data Transfer Objects</span>
    <span style="float: right;"><strong>Page 7 of 35</strong></span>
  </p>
</div>

### Page 7 of 35: Models/User.cs, Models/Parent.cs, Models/Teacher.cs
- **Module:** Module 2: Domain Entities & Data Transfer Objects
- **Component Description:** Core Domain Entity Classes for User Identity and Specialized Profiles
- **Technical Implementation Notes:** Defines the core relational entities matching the SQLite schema with strong typing for User, Parent, and Teacher profile models.

``csharp
namespace HomeTuitionConnect.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // 'Parent', 'Teacher', 'Admin'
        public DateTime CreatedAt { get; set; }
    }
}

namespace HomeTuitionConnect.Models
{
    public class Parent
    {
        public int ParentID { get; set; }
        public int UserID { get; set; }
        public string Address { get; set; } = string.Empty;

        // Navigation property for joined data
        public User? User { get; set; }
    }
}

namespace HomeTuitionConnect.Models
{
    public class Teacher
    {
        public int TeacherID { get; set; }
        public int UserID { get; set; }
        public string Qualification { get; set; } = string.Empty;
        public string Subjects { get; set; } = string.Empty;
        public string Experience { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Fees { get; set; }
        public string Availability { get; set; } = string.Empty;

        // Navigation property for joined data
        public User? User { get; set; }
    }
}
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 2: Domain Entities & Data Transfer Objects</span>
    <span style="float: right;"><strong>Page 8 of 35</strong></span>
  </p>
</div>

### Page 8 of 35: Models/TuitionQuery.cs, Models/Application.cs, Models/ErrorViewModel.cs
- **Module:** Module 2: Domain Entities & Data Transfer Objects
- **Component Description:** Tuition Query Postings, Teacher Application Bids, and Error Representation Models
- **Technical Implementation Notes:** Models tuition requirement attributes (budget, class, subject), tutor applications, and request tracing models.

``csharp
namespace HomeTuitionConnect.Models
{
    public class TuitionQuery
    {
        public int QueryID { get; set; }
        public int ParentID { get; set; }
        public string Class { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        public string PreferredTime { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "Open"; // 'Open', 'Assigned', 'Closed'
        public DateTime DatePosted { get; set; }

        // Navigation / Joined Properties
        public Parent? Parent { get; set; }
        public User? ParentUser { get; set; }
        public int ApplicationCount { get; set; }
    }
}

namespace HomeTuitionConnect.Models
{
    public class Application
    {
        public int ApplicationID { get; set; }
        public int QueryID { get; set; }
        public int TeacherID { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending"; // 'Pending', 'Accepted', 'Rejected'
        public DateTime AppliedDate { get; set; }

        // Navigation / Joined Properties
        public TuitionQuery? Query { get; set; }
        public Teacher? Teacher { get; set; }
        public User? TeacherUser { get; set; }
        public User? ParentUser { get; set; }
        public Parent? Parent { get; set; }
    }
}

namespace HomeTuitionConnect.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 2: Domain Entities & Data Transfer Objects</span>
    <span style="float: right;"><strong>Page 9 of 35</strong></span>
  </p>
</div>

### Page 9 of 35: Models/ViewModels/RegisterViewModel.cs
- **Module:** Module 2: Domain Entities & Data Transfer Objects
- **Component Description:** User Registration ViewModel with Declarative DataAnnotations and Role-Specific Validation
- **Technical Implementation Notes:** Enforces rigorous validation rules: Phone regex, Email format, Password confirmation match, and dynamic Parent/Teacher required properties.

``csharp
using System.ComponentModel.DataAnnotations;

namespace HomeTuitionConnect.Models.ViewModels
{
    public class RegisterViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select your role")]
        public string Role { get; set; } = "Parent"; // 'Parent' or 'Teacher'

        // Parent specific fields
        [Display(Name = "Home Address / Locality")]
        public string? Address { get; set; }

        // Teacher specific fields
        [Display(Name = "Highest Educational Qualification")]
        public string? Qualification { get; set; }

        [Display(Name = "Subjects Offered")]
        public string? Subjects { get; set; }

        [Display(Name = "Teaching Experience (Years/Details)")]
        public string? Experience { get; set; }

        [Display(Name = "Preferred Teaching Location / Area")]
        public string? Location { get; set; }

        [Display(Name = "Expected Monthly Fees (â‚¹)")]
        [Range(0, 1000000, ErrorMessage = "Fees must be a positive amount")]
        public decimal? Fees { get; set; }

        [Display(Name = "Teaching Availability (Days / Hours)")]
        public string? Availability { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Role == "Parent")
            {
                if (string.IsNullOrWhiteSpace(Address))
                {
                    yield return new ValidationResult("Address is required for Parents", new[] { nameof(Address) });
                }
            }
            else if (Role == "Teacher")
            {
                if (string.IsNullOrWhiteSpace(Qualification))
                    yield return new ValidationResult("Qualification is required for Tutors", new[] { nameof(Qualification) });

                if (string.IsNullOrWhiteSpace(Subjects))
                    yield return new ValidationResult("Subjects are required for Tutors", new[] { nameof(Subjects) });

                if (string.IsNullOrWhiteSpace(Experience))
                    yield return new ValidationResult("Teaching Experience is required for Tutors", new[] { nameof(Experience) });

                if (string.IsNullOrWhiteSpace(Location))
                    yield return new ValidationResult("Preferred Location is required for Tutors", new[] { nameof(Location) });

                if (!Fees.HasValue || Fees.Value <= 0)
                    yield return new ValidationResult("Please enter valid expected monthly fees", new[] { nameof(Fees) });

                if (string.IsNullOrWhiteSpace(Availability))
                    yield return new ValidationResult("Availability details are required for Tutors", new[] { nameof(Availability) });
            }
            else
            {
                yield return new ValidationResult("Invalid role selected. Must be Parent or Teacher.", new[] { nameof(Role) });
            }
        }
    }
}
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 2: Domain Entities & Data Transfer Objects</span>
    <span style="float: right;"><strong>Page 10 of 35</strong></span>
  </p>
</div>

### Page 10 of 35: Models/ViewModels/LoginViewModel.cs, LandingPageViewModel.cs, ApplyQueryViewModel.cs
- **Module:** Module 2: Domain Entities & Data Transfer Objects
- **Component Description:** Authentication Credentials, Platform Metric Aggregation, and Teacher Proposal ViewModels
- **Technical Implementation Notes:** DTOs transferring data between controllers and views for authentication, landing metrics, and pitch submission.

``csharp
using System.ComponentModel.DataAnnotations;

namespace HomeTuitionConnect.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }
}

namespace HomeTuitionConnect.Models.ViewModels
{
    public class LandingPageViewModel
    {
        public int TotalTutors { get; set; }
        public int OpenQueries { get; set; }
        public int TotalParents { get; set; }
        public int TotalApplications { get; set; }
        public List<TuitionQuery> FeaturedQueries { get; set; } = new();
    }
}

using System.ComponentModel.DataAnnotations;

namespace HomeTuitionConnect.Models.ViewModels
{
    public class ApplyQueryViewModel
    {
        [Required]
        public int QueryID { get; set; }

        public TuitionQuery? Query { get; set; }

        [Required(ErrorMessage = "Please write a brief pitch/message to the parent")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Application pitch must be between 10 and 1000 characters")]
        [Display(Name = "Your Application Message / Pitch to Parent")]
        public string Message { get; set; } = string.Empty;
    }
}
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 2: Domain Entities & Data Transfer Objects</span>
    <span style="float: right;"><strong>Page 11 of 35</strong></span>
  </p>
</div>

### Page 11 of 35: Models/ViewModels/PostQueryViewModel.cs, ParentDashboardViewModel.cs
- **Module:** Module 2: Domain Entities & Data Transfer Objects
- **Component Description:** Tuition Posting Form Validation and Parent Dashboard Composite Summary
- **Technical Implementation Notes:** Encapsulates query submission validation parameters (Budget range, Class levels) and parent dashboard metrics.

``csharp
using System.ComponentModel.DataAnnotations;

namespace HomeTuitionConnect.Models.ViewModels
{
    public class PostQueryViewModel
    {
        [Required(ErrorMessage = "Class / Grade is required (e.g. Class 10, Class 12, Grade 8)")]
        [Display(Name = "Class / Grade")]
        [StringLength(50)]
        public string Class { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject(s) are required")]
        [Display(Name = "Subject(s) Needed")]
        [StringLength(100)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location / Area is required")]
        [Display(Name = "Locality / Location")]
        [StringLength(150)]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Monthly Budget is required")]
        [Range(100, 1000000, ErrorMessage = "Please enter a realistic monthly budget (min â‚¹100)")]
        [Display(Name = "Monthly Budget (â‚¹)")]
        public decimal Budget { get; set; }

        [Required(ErrorMessage = "Preferred Time / Days is required")]
        [Display(Name = "Preferred Timings & Days")]
        [StringLength(100)]
        public string PreferredTime { get; set; } = string.Empty;

        [Display(Name = "Additional Requirements / Description")]
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string? Description { get; set; }
    }
}

namespace HomeTuitionConnect.Models.ViewModels
{
    public class ParentDashboardViewModel
    {
        public User ParentUser { get; set; } = new();
        public Parent ParentProfile { get; set; } = new();
        public int TotalQueriesCount { get; set; }
        public int OpenQueriesCount { get; set; }
        public int AssignedQueriesCount { get; set; }
        public int ClosedQueriesCount { get; set; }
        public int TotalApplicationsReceived { get; set; }

        public List<ParentQueryItemViewModel> Queries { get; set; } = new();
    }

    public class ParentQueryItemViewModel
    {
        public TuitionQuery Query { get; set; } = new();
        public List<ApplicationApplicantViewModel> Applications { get; set; } = new();
    }

    public class ApplicationApplicantViewModel
    {
        public int ApplicationID { get; set; }
        public int QueryID { get; set; }
        public int TeacherID { get; set; }
        public string TeacherName { get; set; } = string.Empty;
        public string TeacherEmail { get; set; } = string.Empty;
        public string TeacherPhone { get; set; } = string.Empty;
        public string Qualification { get; set; } = string.Empty;
        public string Subjects { get; set; } = string.Empty;
        public string Experience { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Fees { get; set; }
        public string Availability { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime AppliedDate { get; set; }
    }
}
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 2: Domain Entities & Data Transfer Objects</span>
    <span style="float: right;"><strong>Page 12 of 35</strong></span>
  </p>
</div>

### Page 12 of 35: Models/ViewModels/TeacherDashboardViewModel.cs, TeacherProfileViewModel.cs
- **Module:** Module 2: Domain Entities & Data Transfer Objects
- **Component Description:** Teacher Portal Feed Filters, Application Tracker, and Profile Customization Models
- **Technical Implementation Notes:** Powers the tutor dashboard with search filter criteria and manages editable teacher professional profiles.

``csharp
namespace HomeTuitionConnect.Models.ViewModels
{
    public class TeacherDashboardViewModel
    {
        public User TeacherUser { get; set; } = new();
        public Teacher TeacherProfile { get; set; } = new();

        // Search & Filter criteria
        public string? SearchClass { get; set; }
        public string? SearchSubject { get; set; }
        public string? SearchLocation { get; set; }

        // Counts
        public int TotalAvailableQueries { get; set; }
        public int TotalMyApplications { get; set; }
        public int AcceptedApplicationsCount { get; set; }
        public int PendingApplicationsCount { get; set; }

        // Open queries matching filter
        public List<TeacherQueryCardViewModel> AvailableQueries { get; set; } = new();

        // Applications submitted by this teacher
        public List<TeacherApplicationTrackerViewModel> MyApplications { get; set; } = new();
    }

    public class TeacherQueryCardViewModel
    {
        public int QueryID { get; set; }
        public string Class { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        public string PreferredTime { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "Open";
        public DateTime DatePosted { get; set; }
        public string ParentName { get; set; } = string.Empty;
        public bool AlreadyApplied { get; set; }
        public string? ApplicationStatus { get; set; }
    }

    public class TeacherApplicationTrackerViewModel
    {
        public int ApplicationID { get; set; }
        public int QueryID { get; set; }
        public string Class { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string QueryLocation { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        public string PreferredTime { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime AppliedDate { get; set; }
        public string ParentName { get; set; } = string.Empty;

        // Revealed only if Status == "Accepted"
        public string? ParentPhone { get; set; }
        public string? ParentAddress { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace HomeTuitionConnect.Models.ViewModels
{
    public class TeacherProfileViewModel
    {
        public int TeacherID { get; set; }
        public int UserID { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Email Address (Login ID)")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Valid phone number required")]
        [Display(Name = "Contact Phone Number")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Highest Qualification is required")]
        [Display(Name = "Highest Educational Qualification")]
        public string Qualification { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subjects offered are required")]
        [Display(Name = "Subjects Offered")]
        public string Subjects { get; set; } = string.Empty;

        [Required(ErrorMessage = "Teaching experience is required")]
        [Display(Name = "Teaching Experience")]
        public string Experience { get; set; } = string.Empty;

        [Required(ErrorMessage = "Preferred teaching location is required")]
        [Display(Name = "Preferred Teaching Location / Area")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Expected monthly fees are required")]
        [Range(100, 1000000, ErrorMessage = "Please enter valid fees")]
        [Display(Name = "Expected Monthly Fees (â‚¹)")]
        public decimal Fees { get; set; }

        [Required(ErrorMessage = "Availability schedule is required")]
        [Display(Name = "Teaching Availability (Days / Hours)")]
        public string Availability { get; set; } = string.Empty;
    }
}
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 3: Data Access Layer & Repositories</span>
    <span style="float: right;"><strong>Page 13 of 35</strong></span>
  </p>
</div>

### Page 13 of 35: Repositories/IUserRepository.cs & Repositories/UserRepository.cs (Part 1)
- **Module:** Module 3: Data Access Layer & Repositories
- **Component Description:** User Repository Contract and Lookup Logic by Email and Unique Identifier
- **Technical Implementation Notes:** Defines interface methods for user identity and implements parameterized SQL queries preventing SQL Injection.

``csharp
using HomeTuitionConnect.Models;
using HomeTuitionConnect.Models.ViewModels;

namespace HomeTuitionConnect.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(int userId);
        Task<int> RegisterUserAsync(RegisterViewModel model);
        Task<Parent?> GetParentByUserIdAsync(int userId);
        Task<Teacher?> GetTeacherByUserIdAsync(int userId);
        Task<TeacherProfileViewModel?> GetTeacherProfileAsync(int userId);
        Task<bool> UpdateTeacherProfileAsync(TeacherProfileViewModel model);
        Task<List<AdminUserRowViewModel>> GetAllUsersWithDetailsAsync();
        Task<bool> DeleteUserAsync(int userId);
        Task<bool> EmailExistsAsync(string email);
    }
}

// --- Implementation ---

using HomeTuitionConnect.Data;
using HomeTuitionConnect.Models;
using HomeTuitionConnect.Models.ViewModels;
using Microsoft.Data.Sqlite;

namespace HomeTuitionConnect.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IDatabaseHelper _db;

        public UserRepository(IDatabaseHelper db)
        {
            _db = db;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            const string sql = @"
                SELECT UserID, Name, Email, Password, Phone, Role, CreatedAt 
                FROM Users 
                WHERE LOWER(Email) = LOWER(@Email);";

            return await _db.QuerySingleOrDefaultAsync(sql, reader => new User
            {
                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                Password = reader.GetString(reader.GetOrdinal("Password")),
                Phone = reader.GetString(reader.GetOrdinal("Phone")),
                Role = reader.GetString(reader.GetOrdinal("Role")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
            }, new { Email = email.Trim() });
        }

        public async Task<User?> GetByIdAsync(int userId)
        {
            const string sql = @"
                SELECT UserID, Name, Email, Password, Phone, Role, CreatedAt 
                FROM Users 
                WHERE UserID = @UserID;";

            return await _db.QuerySingleOrDefaultAsync(sql, reader => new User
            {
                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                Password = reader.GetString(reader.GetOrdinal("Password")),
                Phone = reader.GetString(reader.GetOrdinal("Phone")),
                Role = reader.GetString(reader.GetOrdinal("Role")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
            }, new { UserID = userId });
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 3: Data Access Layer & Repositories</span>
    <span style="float: right;"><strong>Page 14 of 35</strong></span>
  </p>
</div>

### Page 14 of 35: Repositories/UserRepository.cs (Part 2)
- **Module:** Module 3: Data Access Layer & Repositories
- **Component Description:** Atomic Transactional User Registration with BCrypt Password Hashing and Dual-Table Insertion
- **Technical Implementation Notes:** Executes an atomic transaction that registers a User, hashes the password via BCrypt, and creates the corresponding Parent or Teacher record.

``csharp
            const string sql = "SELECT COUNT(*) FROM Users WHERE LOWER(Email) = LOWER(@Email);";
            var count = await _db.ExecuteScalarAsync<long>(sql, new { Email = email.Trim() });
            return count > 0;
        }

        public async Task<int> RegisterUserAsync(RegisterViewModel model)
        {
            using var conn = _db.CreateConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.Password);

                // 1. Insert User
                long newUserId;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO Users (Name, Email, Password, Phone, Role)
                        VALUES (@Name, @Email, @Password, @Phone, @Role);
                        SELECT last_insert_rowid();";
                    cmd.Parameters.AddWithValue("@Name", model.Name.Trim());
                    cmd.Parameters.AddWithValue("@Email", model.Email.Trim().ToLower());
                    cmd.Parameters.AddWithValue("@Password", hashedPassword);
                    cmd.Parameters.AddWithValue("@Phone", model.Phone.Trim());
                    cmd.Parameters.AddWithValue("@Role", model.Role);

                    newUserId = (long)(await cmd.ExecuteScalarAsync())!;
                }

                // 2. Insert into Parents or Teachers table
                if (model.Role == "Parent")
                {
                    using var cmd = conn.CreateCommand();
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO Parents (UserID, Address)
                        VALUES (@UserID, @Address);";
                    cmd.Parameters.AddWithValue("@UserID", newUserId);
                    cmd.Parameters.AddWithValue("@Address", model.Address?.Trim() ?? string.Empty);
                    await cmd.ExecuteNonQueryAsync();
                }
                else if (model.Role == "Teacher")
                {
                    using var cmd = conn.CreateCommand();
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO Teachers (UserID, Qualification, Subjects, Experience, Location, Fees, Availability)
                        VALUES (@UserID, @Qualification, @Subjects, @Experience, @Location, @Fees, @Availability);";
                    cmd.Parameters.AddWithValue("@UserID", newUserId);
                    cmd.Parameters.AddWithValue("@Qualification", model.Qualification?.Trim() ?? string.Empty);
                    cmd.Parameters.AddWithValue("@Subjects", model.Subjects?.Trim() ?? string.Empty);
                    cmd.Parameters.AddWithValue("@Experience", model.Experience?.Trim() ?? string.Empty);
                    cmd.Parameters.AddWithValue("@Location", model.Location?.Trim() ?? string.Empty);
                    cmd.Parameters.AddWithValue("@Fees", model.Fees ?? 0);
                    cmd.Parameters.AddWithValue("@Availability", model.Availability?.Trim() ?? string.Empty);
                    await cmd.ExecuteNonQueryAsync();
                }

                transaction.Commit();
                return (int)newUserId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<Parent?> GetParentByUserIdAsync(int userId)
        {
            const string sql = @"
                SELECT ParentID, UserID, Address 
                FROM Parents 
                WHERE UserID = @UserID;";

            return await _db.QuerySingleOrDefaultAsync(sql, reader => new Parent
            {
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 3: Data Access Layer & Repositories</span>
    <span style="float: right;"><strong>Page 15 of 35</strong></span>
  </p>
</div>

### Page 15 of 35: Repositories/UserRepository.cs (Part 3)
- **Module:** Module 3: Data Access Layer & Repositories
- **Component Description:** Teacher Profile Retrieval, Profile Updates, and Cascade Account Deletion
- **Technical Implementation Notes:** Performs SQL joins across Users and Teachers tables for profile editing, and handles administrative account deletion.

``csharp
                ParentID = reader.GetInt32(reader.GetOrdinal("ParentID")),
                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                Address = reader.GetString(reader.GetOrdinal("Address"))
            }, new { UserID = userId });
        }

        public async Task<Teacher?> GetTeacherByUserIdAsync(int userId)
        {
            const string sql = @"
                SELECT TeacherID, UserID, Qualification, Subjects, Experience, Location, Fees, Availability 
                FROM Teachers 
                WHERE UserID = @UserID;";

            return await _db.QuerySingleOrDefaultAsync(sql, reader => new Teacher
            {
                TeacherID = reader.GetInt32(reader.GetOrdinal("TeacherID")),
                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                Qualification = reader.GetString(reader.GetOrdinal("Qualification")),
                Subjects = reader.GetString(reader.GetOrdinal("Subjects")),
                Experience = reader.GetString(reader.GetOrdinal("Experience")),
                Location = reader.GetString(reader.GetOrdinal("Location")),
                Fees = Convert.ToDecimal(reader.GetDouble(reader.GetOrdinal("Fees"))),
                Availability = reader.GetString(reader.GetOrdinal("Availability"))
            }, new { UserID = userId });
        }

        public async Task<TeacherProfileViewModel?> GetTeacherProfileAsync(int userId)
        {
            const string sql = @"
                SELECT u.UserID, u.Name, u.Email, u.Phone,
                       t.TeacherID, t.Qualification, t.Subjects, t.Experience, t.Location, t.Fees, t.Availability
                FROM Users u
                INNER JOIN Teachers t ON u.UserID = t.UserID
                WHERE u.UserID = @UserID;";

            return await _db.QuerySingleOrDefaultAsync(sql, reader => new TeacherProfileViewModel
            {
                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                Phone = reader.GetString(reader.GetOrdinal("Phone")),
                TeacherID = reader.GetInt32(reader.GetOrdinal("TeacherID")),
                Qualification = reader.GetString(reader.GetOrdinal("Qualification")),
                Subjects = reader.GetString(reader.GetOrdinal("Subjects")),
                Experience = reader.GetString(reader.GetOrdinal("Experience")),
                Location = reader.GetString(reader.GetOrdinal("Location")),
                Fees = Convert.ToDecimal(reader.GetDouble(reader.GetOrdinal("Fees"))),
                Availability = reader.GetString(reader.GetOrdinal("Availability"))
            }, new { UserID = userId });
        }

        public async Task<bool> UpdateTeacherProfileAsync(TeacherProfileViewModel model)
        {
            using var conn = _db.CreateConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                // Update Users table (Name, Phone)
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        UPDATE Users 
                        SET Name = @Name, Phone = @Phone 
                        WHERE UserID = @UserID;";
                    cmd.Parameters.AddWithValue("@Name", model.Name.Trim());
                    cmd.Parameters.AddWithValue("@Phone", model.Phone.Trim());
                    cmd.Parameters.AddWithValue("@UserID", model.UserID);
                    await cmd.ExecuteNonQueryAsync();
                }

                // Update Teachers table
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        UPDATE Teachers 
                        SET Qualification = @Qualification,
                            Subjects = @Subjects,
                            Experience = @Experience,
                            Location = @Location,
                            Fees = @Fees,
                            Availability = @Availability
                        WHERE TeacherID = @TeacherID;";
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 3: Data Access Layer & Repositories</span>
    <span style="float: right;"><strong>Page 16 of 35</strong></span>
  </p>
</div>

### Page 16 of 35: Repositories/ITuitionQueryRepository.cs & TuitionQueryRepository.cs (Part 1)
- **Module:** Module 3: Data Access Layer & Repositories
- **Component Description:** Tuition Query Contract, Creation Logic, and Comprehensive Query Detail Fetching
- **Technical Implementation Notes:** Implements CreateQueryAsync and GetQueryByIdAsync with relational joins fetching parent contact details.

``csharp
using HomeTuitionConnect.Models;
using HomeTuitionConnect.Models.ViewModels;

namespace HomeTuitionConnect.Repositories
{
    public interface ITuitionQueryRepository
    {
        Task<int> CreateQueryAsync(int parentId, PostQueryViewModel model);
        Task<TuitionQuery?> GetQueryByIdAsync(int queryId);
        Task<List<TuitionQuery>> GetQueriesByParentIdAsync(int parentId);
        Task<List<TeacherQueryCardViewModel>> GetOpenQueriesForTeacherAsync(string? searchClass, string? searchSubject, string? searchLocation, int teacherId);
        Task<bool> CloseQueryAsync(int queryId, int parentId);
        Task<bool> DeleteQueryAsync(int queryId);
        Task<List<TuitionQuery>> GetFeaturedQueriesAsync(int count);
        Task<List<AdminQueryRowViewModel>> GetAllQueriesForAdminAsync();
        Task<(int total, int open, int assigned, int closed)> GetCountsForParentAsync(int parentId);
    }
}

// --- Implementation ---

using HomeTuitionConnect.Data;
using HomeTuitionConnect.Models;
using HomeTuitionConnect.Models.ViewModels;

namespace HomeTuitionConnect.Repositories
{
    public class TuitionQueryRepository : ITuitionQueryRepository
    {
        private readonly IDatabaseHelper _db;

        public TuitionQueryRepository(IDatabaseHelper db)
        {
            _db = db;
        }

        public async Task<int> CreateQueryAsync(int parentId, PostQueryViewModel model)
        {
            const string sql = @"
                INSERT INTO TuitionQueries (ParentID, Class, Subject, Location, Budget, PreferredTime, Description, Status)
                VALUES (@ParentID, @Class, @Subject, @Location, @Budget, @PreferredTime, @Description, 'Open');
                SELECT last_insert_rowid();";

            var id = await _db.ExecuteScalarAsync<long>(sql, new
            {
                ParentID = parentId,
                Class = model.Class.Trim(),
                Subject = model.Subject.Trim(),
                Location = model.Location.Trim(),
                Budget = model.Budget,
                PreferredTime = model.PreferredTime.Trim(),
                Description = model.Description?.Trim()
            });

            return (int)id;
        }

        public async Task<TuitionQuery?> GetQueryByIdAsync(int queryId)
        {
            const string sql = @"
                SELECT q.QueryID, q.ParentID, q.Class, q.Subject, q.Location, q.Budget, 
                       q.PreferredTime, q.Description, q.Status, q.DatePosted,
                       u.Name AS ParentName, u.Phone AS ParentPhone, u.Email AS ParentEmail,
                       p.Address AS ParentAddress
                FROM TuitionQueries q
                INNER JOIN Parents p ON q.ParentID = p.ParentID
                INNER JOIN Users u ON p.UserID = u.UserID
                WHERE q.QueryID = @QueryID;";

            return await _db.QuerySingleOrDefaultAsync(sql, reader => new TuitionQuery
            {
                QueryID = reader.GetInt32(reader.GetOrdinal("QueryID")),
                ParentID = reader.GetInt32(reader.GetOrdinal("ParentID")),
                Class = reader.GetString(reader.GetOrdinal("Class")),
                Subject = reader.GetString(reader.GetOrdinal("Subject")),
                Location = reader.GetString(reader.GetOrdinal("Location")),
                Budget = Convert.ToDecimal(reader.GetDouble(reader.GetOrdinal("Budget"))),
                PreferredTime = reader.GetString(reader.GetOrdinal("PreferredTime")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                DatePosted = reader.GetDateTime(reader.GetOrdinal("DatePosted")),
                ParentUser = new User
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 3: Data Access Layer & Repositories</span>
    <span style="float: right;"><strong>Page 17 of 35</strong></span>
  </p>
</div>

### Page 17 of 35: Repositories/TuitionQueryRepository.cs (Part 2)
- **Module:** Module 3: Data Access Layer & Repositories
- **Component Description:** Multi-Criteria Dynamic Search Engine for Tuition Requirements
- **Technical Implementation Notes:** Builds dynamic WHERE clauses in SQLite to filter open queries by class, subject, and geographic location.

``csharp
                {
                    Name = reader.GetString(reader.GetOrdinal("ParentName")),
                    Phone = reader.GetString(reader.GetOrdinal("ParentPhone")),
                    Email = reader.GetString(reader.GetOrdinal("ParentEmail"))
                },
                Parent = new Parent
                {
                    ParentID = reader.GetInt32(reader.GetOrdinal("ParentID")),
                    Address = reader.GetString(reader.GetOrdinal("ParentAddress"))
                }
            }, new { QueryID = queryId });
        }

        public async Task<List<TuitionQuery>> GetQueriesByParentIdAsync(int parentId)
        {
            const string sql = @"
                SELECT q.QueryID, q.ParentID, q.Class, q.Subject, q.Location, q.Budget, 
                       q.PreferredTime, q.Description, q.Status, q.DatePosted,
                       (SELECT COUNT(*) FROM Applications a WHERE a.QueryID = q.QueryID) AS ApplicationCount
                FROM TuitionQueries q
                WHERE q.ParentID = @ParentID
                ORDER BY q.DatePosted DESC;";

            return await _db.QueryAsync(sql, reader => new TuitionQuery
            {
                QueryID = reader.GetInt32(reader.GetOrdinal("QueryID")),
                ParentID = reader.GetInt32(reader.GetOrdinal("ParentID")),
                Class = reader.GetString(reader.GetOrdinal("Class")),
                Subject = reader.GetString(reader.GetOrdinal("Subject")),
                Location = reader.GetString(reader.GetOrdinal("Location")),
                Budget = Convert.ToDecimal(reader.GetDouble(reader.GetOrdinal("Budget"))),
                PreferredTime = reader.GetString(reader.GetOrdinal("PreferredTime")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                DatePosted = reader.GetDateTime(reader.GetOrdinal("DatePosted")),
                ApplicationCount = reader.GetInt32(reader.GetOrdinal("ApplicationCount"))
            }, new { ParentID = parentId });
        }

        public async Task<List<TeacherQueryCardViewModel>> GetOpenQueriesForTeacherAsync(
            string? searchClass, string? searchSubject, string? searchLocation, int teacherId)
        {
            var sql = @"
                SELECT q.QueryID, q.Class, q.Subject, q.Location, q.Budget, 
                       q.PreferredTime, q.Description, q.Status, q.DatePosted,
                       u.Name AS ParentName,
                       CASE WHEN app.ApplicationID IS NOT NULL THEN 1 ELSE 0 END AS AlreadyApplied,
                       app.Status AS ApplicationStatus
                FROM TuitionQueries q
                INNER JOIN Parents p ON q.ParentID = p.ParentID
                INNER JOIN Users u ON p.UserID = u.UserID
                LEFT JOIN Applications app ON q.QueryID = app.QueryID AND app.TeacherID = @TeacherID
                WHERE q.Status = 'Open'";

            var parameters = new Dictionary<string, object?>
            {
                { "TeacherID", teacherId }
            };

            if (!string.IsNullOrWhiteSpace(searchClass))
            {
                sql += " AND LOWER(q.Class) LIKE @SearchClass";
                parameters.Add("SearchClass", "%" + searchClass.Trim().ToLower() + "%");
            }

            if (!string.IsNullOrWhiteSpace(searchSubject))
            {
                sql += " AND LOWER(q.Subject) LIKE @SearchSubject";
                parameters.Add("SearchSubject", "%" + searchSubject.Trim().ToLower() + "%");
            }

            if (!string.IsNullOrWhiteSpace(searchLocation))
            {
                sql += " AND LOWER(q.Location) LIKE @SearchLocation";
                parameters.Add("SearchLocation", "%" + searchLocation.Trim().ToLower() + "%");
            }

            sql += " ORDER BY q.DatePosted DESC;";

            return await _db.QueryAsync(sql, reader => new TeacherQueryCardViewModel
            {
                QueryID = reader.GetInt32(reader.GetOrdinal("QueryID")),
                Class = reader.GetString(reader.GetOrdinal("Class")),
                Subject = reader.GetString(reader.GetOrdinal("Subject")),
                Location = reader.GetString(reader.GetOrdinal("Location")),
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 3: Data Access Layer & Repositories</span>
    <span style="float: right;"><strong>Page 18 of 35</strong></span>
  </p>
</div>

### Page 18 of 35: Repositories/TuitionQueryRepository.cs (Part 3)
- **Module:** Module 3: Data Access Layer & Repositories
- **Component Description:** Parent Query Listings, Status Transitions (Open/Assigned/Closed), and Counter Queries
- **Technical Implementation Notes:** Handles lifecycle transitions of tuition queries and aggregates real-time metrics for parent dashboards.

``csharp
                Budget = Convert.ToDecimal(reader.GetDouble(reader.GetOrdinal("Budget"))),
                PreferredTime = reader.GetString(reader.GetOrdinal("PreferredTime")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                DatePosted = reader.GetDateTime(reader.GetOrdinal("DatePosted")),
                ParentName = reader.GetString(reader.GetOrdinal("ParentName")),
                AlreadyApplied = reader.GetInt32(reader.GetOrdinal("AlreadyApplied")) == 1,
                ApplicationStatus = reader.IsDBNull(reader.GetOrdinal("ApplicationStatus")) ? null : reader.GetString(reader.GetOrdinal("ApplicationStatus"))
            }, parameters);
        }

        public async Task<bool> CloseQueryAsync(int queryId, int parentId)
        {
            const string sql = @"
                UPDATE TuitionQueries 
                SET Status = 'Closed' 
                WHERE QueryID = @QueryID AND ParentID = @ParentID;";

            var rows = await _db.ExecuteNonQueryAsync(sql, new { QueryID = queryId, ParentID = parentId });
            return rows > 0;
        }

        public async Task<bool> DeleteQueryAsync(int queryId)
        {
            const string sql = "DELETE FROM TuitionQueries WHERE QueryID = @QueryID;";
            var rows = await _db.ExecuteNonQueryAsync(sql, new { QueryID = queryId });
            return rows > 0;
        }

        public async Task<List<TuitionQuery>> GetFeaturedQueriesAsync(int count)
        {
            const string sql = @"
                SELECT q.QueryID, q.ParentID, q.Class, q.Subject, q.Location, q.Budget, 
                       q.PreferredTime, q.Description, q.Status, q.DatePosted,
                       u.Name AS ParentName
                FROM TuitionQueries q
                INNER JOIN Parents p ON q.ParentID = p.ParentID
                INNER JOIN Users u ON p.UserID = u.UserID
                WHERE q.Status = 'Open'
                ORDER BY q.DatePosted DESC
                LIMIT @Limit;";

            return await _db.QueryAsync(sql, reader => new TuitionQuery
            {
                QueryID = reader.GetInt32(reader.GetOrdinal("QueryID")),
                ParentID = reader.GetInt32(reader.GetOrdinal("ParentID")),
                Class = reader.GetString(reader.GetOrdinal("Class")),
                Subject = reader.GetString(reader.GetOrdinal("Subject")),
                Location = reader.GetString(reader.GetOrdinal("Location")),
                Budget = Convert.ToDecimal(reader.GetDouble(reader.GetOrdinal("Budget"))),
                PreferredTime = reader.GetString(reader.GetOrdinal("PreferredTime")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                DatePosted = reader.GetDateTime(reader.GetOrdinal("DatePosted")),
                ParentUser = new User
                {
                    Name = reader.GetString(reader.GetOrdinal("ParentName"))
                }
            }, new { Limit = count });
        }

        public async Task<List<AdminQueryRowViewModel>> GetAllQueriesForAdminAsync()
        {
            const string sql = @"
                SELECT q.QueryID, q.ParentID, q.Class, q.Subject, q.Location, q.Budget,
                       q.PreferredTime, q.Status, q.DatePosted,
                       u.Name AS ParentName, u.Email AS ParentEmail,
                       (SELECT COUNT(*) FROM Applications a WHERE a.QueryID = q.QueryID) AS ApplicationCount
                FROM TuitionQueries q
                INNER JOIN Parents p ON q.ParentID = p.ParentID
                INNER JOIN Users u ON p.UserID = u.UserID
                ORDER BY q.DatePosted DESC;";

            return await _db.QueryAsync(sql, reader => new AdminQueryRowViewModel
            {
                QueryID = reader.GetInt32(reader.GetOrdinal("QueryID")),
                ParentID = reader.GetInt32(reader.GetOrdinal("ParentID")),
                Class = reader.GetString(reader.GetOrdinal("Class")),
                Subject = reader.GetString(reader.GetOrdinal("Subject")),
                Location = reader.GetString(reader.GetOrdinal("Location")),
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 3: Data Access Layer & Repositories</span>
    <span style="float: right;"><strong>Page 19 of 35</strong></span>
  </p>
</div>

### Page 19 of 35: Repositories/IApplicationRepository.cs & ApplicationRepository.cs (Part 1)
- **Module:** Module 3: Data Access Layer & Repositories
- **Component Description:** Application Repository Contract, Submission Engine, and Applicant Retrieval
- **Technical Implementation Notes:** Enforces application rules, prevents duplicate applications by the same tutor, and queries applicants for parents.

``csharp
using HomeTuitionConnect.Models.ViewModels;

namespace HomeTuitionConnect.Repositories
{
    public interface IApplicationRepository
    {
        Task<int> CreateApplicationAsync(int queryId, int teacherId, string message);
        Task<bool> HasTeacherAppliedAsync(int queryId, int teacherId);
        Task<List<ApplicationApplicantViewModel>> GetApplicationsForQueryAsync(int queryId);
        Task<List<TeacherApplicationTrackerViewModel>> GetApplicationsByTeacherIdAsync(int teacherId);
        Task<bool> AcceptApplicationAsync(int applicationId, int parentId);
        Task<bool> RejectApplicationAsync(int applicationId, int parentId);
        Task<List<AdminApplicationRowViewModel>> GetAllApplicationsForAdminAsync();
        Task<int> GetTotalApplicationsCountAsync();
    }
}

// --- Implementation ---

using HomeTuitionConnect.Data;
using HomeTuitionConnect.Models.ViewModels;

namespace HomeTuitionConnect.Repositories
{
    public class ApplicationRepository : IApplicationRepository
    {
        private readonly IDatabaseHelper _db;

        public ApplicationRepository(IDatabaseHelper db)
        {
            _db = db;
        }

        public async Task<int> CreateApplicationAsync(int queryId, int teacherId, string message)
        {
            const string sql = @"
                INSERT INTO Applications (QueryID, TeacherID, Message, Status)
                VALUES (@QueryID, @TeacherID, @Message, 'Pending');
                SELECT last_insert_rowid();";

            var id = await _db.ExecuteScalarAsync<long>(sql, new
            {
                QueryID = queryId,
                TeacherID = teacherId,
                Message = message.Trim()
            });

            return (int)id;
        }

        public async Task<bool> HasTeacherAppliedAsync(int queryId, int teacherId)
        {
            const string sql = @"
                SELECT COUNT(*) 
                FROM Applications 
                WHERE QueryID = @QueryID AND TeacherID = @TeacherID;";

            var count = await _db.ExecuteScalarAsync<long>(sql, new
            {
                QueryID = queryId,
                TeacherID = teacherId
            });

            return count > 0;
        }

        public async Task<List<ApplicationApplicantViewModel>> GetApplicationsForQueryAsync(int queryId)
        {
            const string sql = @"
                SELECT a.ApplicationID, a.QueryID, a.TeacherID, a.Message, a.Status, a.AppliedDate,
                       u.Name AS TeacherName, u.Email AS TeacherEmail, u.Phone AS TeacherPhone,
                       t.Qualification, t.Subjects, t.Experience, t.Location, t.Fees, t.Availability
                FROM Applications a
                INNER JOIN Teachers t ON a.TeacherID = t.TeacherID
                INNER JOIN Users u ON t.UserID = u.UserID
                WHERE a.QueryID = @QueryID
                ORDER BY a.AppliedDate DESC;";

            return await _db.QueryAsync(sql, reader => new ApplicationApplicantViewModel
            {
                ApplicationID = reader.GetInt32(reader.GetOrdinal("ApplicationID")),
                QueryID = reader.GetInt32(reader.GetOrdinal("QueryID")),
                TeacherID = reader.GetInt32(reader.GetOrdinal("TeacherID")),
                Message = reader.GetString(reader.GetOrdinal("Message")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 3: Data Access Layer & Repositories</span>
    <span style="float: right;"><strong>Page 20 of 35</strong></span>
  </p>
</div>

### Page 20 of 35: Repositories/ApplicationRepository.cs (Part 2) & Repositories/AdminRepository.cs
- **Module:** Module 3: Data Access Layer & Repositories
- **Component Description:** Atomic Tutor Acceptance Transaction and Admin Platform Metrics Aggregation
- **Technical Implementation Notes:** Performs transactional acceptance: assigns tutor, marks query 'Assigned', rejects competing applicants, and computes admin platform counts.

``csharp
        {
            using var conn = _db.CreateConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                // Verify application belongs to parent's query
                long queryId;
                using (var checkCmd = conn.CreateCommand())
                {
                    checkCmd.Transaction = transaction;
                    checkCmd.CommandText = @"
                        SELECT a.QueryID 
                        FROM Applications a
                        INNER JOIN TuitionQueries q ON a.QueryID = q.QueryID
                        WHERE a.ApplicationID = @AppID AND q.ParentID = @ParentID;";
                    checkCmd.Parameters.AddWithValue("@AppID", applicationId);
                    checkCmd.Parameters.AddWithValue("@ParentID", parentId);
                    var qResult = await checkCmd.ExecuteScalarAsync();
                    if (qResult == null) return false;
                    queryId = (long)qResult;
                }

                // 1. Mark this application as 'Accepted'
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = "UPDATE Applications SET Status = 'Accepted' WHERE ApplicationID = @AppID;";
                    cmd.Parameters.AddWithValue("@AppID", applicationId);
                    await cmd.ExecuteNonQueryAsync();
                }

                // 2. Mark Query as 'Assigned'
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = "UPDATE TuitionQueries SET Status = 'Assigned' WHERE QueryID = @QueryID;";
                    cmd.Parameters.AddWithValue("@QueryID", queryId);
                    await cmd.ExecuteNonQueryAsync();
                }

                // 3. Mark other pending applications for this query as 'Rejected'
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        UPDATE Applications 
                        SET Status = 'Rejected' 
                        WHERE QueryID = @QueryID AND ApplicationID != @AppID AND Status = 'Pending';";
                    cmd.Parameters.AddWithValue("@QueryID", queryId);
                    cmd.Parameters.AddWithValue("@AppID", applicationId);
                    await cmd.ExecuteNonQueryAsync();
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

// --- Admin Analytics Repository ---

using HomeTuitionConnect.Data;
using HomeTuitionConnect.Models.ViewModels;

namespace HomeTuitionConnect.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly IDatabaseHelper _db;
        private readonly IUserRepository _userRepo;
        private readonly ITuitionQueryRepository _queryRepo;
        private readonly IApplicationRepository _appRepo;

        public AdminRepository(
            IDatabaseHelper db,
            IUserRepository userRepo,
            ITuitionQueryRepository queryRepo,
            IApplicationRepository appRepo)
        {
            _db = db;
            _userRepo = userRepo;
            _queryRepo = queryRepo;
            _appRepo = appRepo;
        }

        public async Task<AdminDashboardViewModel> GetAdminDashboardDataAsync(int currentAdminUserId)
        {
            var model = new AdminDashboardViewModel
            {
                CurrentAdminUserId = currentAdminUserId
            };

            // Metrics queries
            const string statsSql = @"
                SELECT 
                    (SELECT COUNT(*) FROM Users) AS TotalUsers,
                    (SELECT COUNT(*) FROM Users WHERE Role = 'Parent') AS TotalParents,
                    (SELECT COUNT(*) FROM Users WHERE Role = 'Teacher') AS TotalTeachers,
                    (SELECT COUNT(*) FROM TuitionQueries WHERE Status = 'Open') AS OpenQueries,
                    (SELECT COUNT(*) FROM TuitionQueries) AS TotalQueries,
                    (SELECT COUNT(*) FROM Applications) AS TotalApplications;";

            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = statsSql;
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 4: Business Logic & Controllers</span>
    <span style="float: right;"><strong>Page 21 of 35</strong></span>
  </p>
</div>

### Page 21 of 35: Controllers/AccountController.cs (Part 1)
- **Module:** Module 4: Business Logic & Controllers
- **Component Description:** Authentication Controller - Secure Login Action and Claims Identity Cookie Generation
- **Technical Implementation Notes:** Handles GET/POST login, verifies BCrypt password hash, constructs ClaimsPrincipal, and creates persistent authentication cookie.

``csharp
using System.Security.Claims;
using HomeTuitionConnect.Models.ViewModels;
using HomeTuitionConnect.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace HomeTuitionConnect.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserRepository _userRepo;

        public AccountController(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectBasedOnRole();
            }

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userRepo.GetByEmailAsync(model.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.Password))
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            TempData["SuccessMessage"] = $"Welcome back, {user.Name}!";

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectBasedOnRole(user.Role);
        }

``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 4: Business Logic & Controllers</span>
    <span style="float: right;"><strong>Page 22 of 35</strong></span>
  </p>
</div>

### Page 22 of 35: Controllers/AccountController.cs (Part 2)
- **Module:** Module 4: Business Logic & Controllers
- **Component Description:** Registration Controller - User Onboarding, Role-Based Routing, and Session Sign-Out
- **Technical Implementation Notes:** Validates registration requests, checks email uniqueness, and routes users to appropriate dashboards based on role.

``csharp
        [HttpGet]
        public IActionResult Register(string? role = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectBasedOnRole();
            }

            var model = new RegisterViewModel
            {
                Role = (role?.Equals("Teacher", StringComparison.OrdinalIgnoreCase) == true) ? "Teacher" : "Parent"
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (await _userRepo.EmailExistsAsync(model.Email))
            {
                ModelState.AddModelError("Email", "This email address is already registered.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _userRepo.RegisterUserAsync(model);
                TempData["SuccessMessage"] = "Registration successful! Please login with your credentials.";
                return RedirectToAction("Login", new { email = model.Email });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred during registration: " + ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["SuccessMessage"] = "You have been logged out successfully.";
            return RedirectToAction("Index", "Home");
        }

        private IActionResult RedirectBasedOnRole(string? role = null)
        {
            var userRole = role ?? User.FindFirstValue(ClaimTypes.Role);

            return userRole switch
            {
                "Admin" => RedirectToAction("Dashboard", "Admin"),
                "Teacher" => RedirectToAction("Dashboard", "Teacher"),
                "Parent" => RedirectToAction("Dashboard", "Parent"),
                _ => RedirectToAction("Index", "Home")
            };
        }
    }
}
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 4: Business Logic & Controllers</span>
    <span style="float: right;"><strong>Page 23 of 35</strong></span>
  </p>
</div>

### Page 23 of 35: Controllers/ParentController.cs (Part 1)
- **Module:** Module 4: Business Logic & Controllers
- **Component Description:** Parent Portal Controller - Role Authorization and Query Dashboard Aggregation
- **Technical Implementation Notes:** Guards actions with [Authorize(Roles = 'Parent')], retrieves logged-in parent context, and compiles posted queries and bids.

``csharp
using System.Security.Claims;
using HomeTuitionConnect.Models;
using HomeTuitionConnect.Models.ViewModels;
using HomeTuitionConnect.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeTuitionConnect.Controllers
{
    [Authorize(Roles = "Parent")]
    public class ParentController : Controller
    {
        private readonly IUserRepository _userRepo;
        private readonly ITuitionQueryRepository _queryRepo;
        private readonly IApplicationRepository _appRepo;

        public ParentController(
            IUserRepository userRepo,
            ITuitionQueryRepository queryRepo,
            IApplicationRepository appRepo)
        {
            _userRepo = userRepo;
            _queryRepo = queryRepo;
            _appRepo = appRepo;
        }

        private async Task<(User user, Parent parent)?> GetCurrentParentAsync()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return null;

            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null) return null;

            var parent = await _userRepo.GetParentByUserIdAsync(userId);
            if (parent == null) return null;

            return (user, parent);
        }

        public async Task<IActionResult> Dashboard()
        {
            var current = await GetCurrentParentAsync();
            if (current == null) return RedirectToAction("Login", "Account");

            var (user, parent) = current.Value;
            var queries = await _queryRepo.GetQueriesByParentIdAsync(parent.ParentID);
            var (total, open, assigned, closed) = await _queryRepo.GetCountsForParentAsync(parent.ParentID);

            var queryItems = new List<ParentQueryItemViewModel>();
            int totalApplications = 0;

            foreach (var q in queries)
            {
                var apps = await _appRepo.GetApplicationsForQueryAsync(q.QueryID);
                totalApplications += apps.Count;
                queryItems.Add(new ParentQueryItemViewModel
                {
                    Query = q,
                    Applications = apps
                });
            }

            var model = new ParentDashboardViewModel
            {
                ParentUser = user,
                ParentProfile = parent,
                TotalQueriesCount = total,
                OpenQueriesCount = open,
                AssignedQueriesCount = assigned,
                ClosedQueriesCount = closed,
                TotalApplicationsReceived = totalApplications,
                Queries = queryItems
            };

            return View(model);
        }

        [HttpGet]
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 4: Business Logic & Controllers</span>
    <span style="float: right;"><strong>Page 24 of 35</strong></span>
  </p>
</div>

### Page 24 of 35: Controllers/ParentController.cs (Part 2)
- **Module:** Module 4: Business Logic & Controllers
- **Component Description:** Parent Actions - Query Creation, Tutor Hiring Acceptance, and Query Closing
- **Technical Implementation Notes:** Handles tuition posting submission, confirms tutor acceptance via transactional repository, and toggles query closing.

``csharp
        public IActionResult PostQuery()
        {
            return View(new PostQueryViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostQuery(PostQueryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var current = await GetCurrentParentAsync();
            if (current == null) return RedirectToAction("Login", "Account");

            try
            {
                await _queryRepo.CreateQueryAsync(current.Value.parent.ParentID, model);
                TempData["SuccessMessage"] = "Tuition query posted successfully! Qualified tutors in your area can now view and apply.";
                return RedirectToAction(nameof(Dashboard));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Failed to post query: " + ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CloseQuery(int queryId)
        {
            var current = await GetCurrentParentAsync();
            if (current == null) return RedirectToAction("Login", "Account");

            var success = await _queryRepo.CloseQueryAsync(queryId, current.Value.parent.ParentID);
            if (success)
            {
                TempData["SuccessMessage"] = "Tuition query marked as Closed.";
            }
            else
            {
                TempData["ErrorMessage"] = "Could not close the query or unauthorized action.";
            }

            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AcceptApplication(int applicationId)
        {
            var current = await GetCurrentParentAsync();
            if (current == null) return RedirectToAction("Login", "Account");

            var success = await _appRepo.AcceptApplicationAsync(applicationId, current.Value.parent.ParentID);
            if (success)
            {
                TempData["SuccessMessage"] = "Tutor application Accepted! The query status has been updated to Assigned, and your contact details are now unlocked for this tutor.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to accept application or unauthorized action.";
            }

            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectApplication(int applicationId)
        {
            var current = await GetCurrentParentAsync();
            if (current == null) return RedirectToAction("Login", "Account");

            var success = await _appRepo.RejectApplicationAsync(applicationId, current.Value.parent.ParentID);
            if (success)
            {
                TempData["SuccessMessage"] = "Tutor application has been Rejected.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to reject application or unauthorized action.";
            }

            return RedirectToAction(nameof(Dashboard));
        }
    }
}
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 4: Business Logic & Controllers</span>
    <span style="float: right;"><strong>Page 25 of 35</strong></span>
  </p>
</div>

### Page 25 of 35: Controllers/TeacherController.cs (Part 1)
- **Module:** Module 4: Business Logic & Controllers
- **Component Description:** Teacher Portal Controller - Feed Filtering, Query Browsing, and Application History Tracker
- **Technical Implementation Notes:** Filters open requirements matching tutor specializations, displays pending/accepted status, and exposes parent contact upon acceptance.

``csharp
using System.Security.Claims;
using HomeTuitionConnect.Models;
using HomeTuitionConnect.Models.ViewModels;
using HomeTuitionConnect.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeTuitionConnect.Controllers
{
    [Authorize(Roles = "Teacher")]
    public class TeacherController : Controller
    {
        private readonly IUserRepository _userRepo;
        private readonly ITuitionQueryRepository _queryRepo;
        private readonly IApplicationRepository _appRepo;

        public TeacherController(
            IUserRepository userRepo,
            ITuitionQueryRepository queryRepo,
            IApplicationRepository appRepo)
        {
            _userRepo = userRepo;
            _queryRepo = queryRepo;
            _appRepo = appRepo;
        }

        private async Task<(User user, Teacher teacher)?> GetCurrentTeacherAsync()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return null;

            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null) return null;

            var teacher = await _userRepo.GetTeacherByUserIdAsync(userId);
            if (teacher == null) return null;

            return (user, teacher);
        }

        public async Task<IActionResult> Dashboard(string? searchClass, string? searchSubject, string? searchLocation)
        {
            var current = await GetCurrentTeacherAsync();
            if (current == null) return RedirectToAction("Login", "Account");

            var (user, teacher) = current.Value;

            var openQueries = await _queryRepo.GetOpenQueriesForTeacherAsync(
                searchClass, searchSubject, searchLocation, teacher.TeacherID);

            var myApplications = await _appRepo.GetApplicationsByTeacherIdAsync(teacher.TeacherID);

            var model = new TeacherDashboardViewModel
            {
                TeacherUser = user,
                TeacherProfile = teacher,
                SearchClass = searchClass,
                SearchSubject = searchSubject,
                SearchLocation = searchLocation,
                TotalAvailableQueries = openQueries.Count,
                TotalMyApplications = myApplications.Count,
                AcceptedApplicationsCount = myApplications.Count(a => a.Status == "Accepted"),
                PendingApplicationsCount = myApplications.Count(a => a.Status == "Pending"),
                AvailableQueries = openQueries,
                MyApplications = myApplications
            };

            return View(model);
        }

        [HttpGet]
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 4: Business Logic & Controllers</span>
    <span style="float: right;"><strong>Page 26 of 35</strong></span>
  </p>
</div>

### Page 26 of 35: Controllers/TeacherController.cs (Part 2)
- **Module:** Module 4: Business Logic & Controllers
- **Component Description:** Teacher Application Engine - Pitch Proposal Submission and Profile Management
- **Technical Implementation Notes:** Validates eligibility to apply, prevents duplicate bids, and allows tutors to update qualifications, subjects, and fees.

``csharp
        public async Task<IActionResult> Apply(int id)
        {
            var current = await GetCurrentTeacherAsync();
            if (current == null) return RedirectToAction("Login", "Account");

            var query = await _queryRepo.GetQueryByIdAsync(id);
            if (query == null)
            {
                TempData["ErrorMessage"] = "Tuition query not found.";
                return RedirectToAction(nameof(Dashboard));
            }

            if (query.Status != "Open")
            {
                TempData["ErrorMessage"] = "This tuition query is no longer open for applications.";
                return RedirectToAction(nameof(Dashboard));
            }

            if (await _appRepo.HasTeacherAppliedAsync(id, current.Value.teacher.TeacherID))
            {
                TempData["ErrorMessage"] = "You have already applied for this tuition query.";
                return RedirectToAction(nameof(Dashboard));
            }

            var model = new ApplyQueryViewModel
            {
                QueryID = query.QueryID,
                Query = query,
                Message = $"Hello, I am interested in teaching this requirement. With my background in {current.Value.teacher.Qualification} and expertise in {current.Value.teacher.Subjects}, I can provide comprehensive guidance and individual attention to the student."
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(ApplyQueryViewModel model)
        {
            var current = await GetCurrentTeacherAsync();
            if (current == null) return RedirectToAction("Login", "Account");

            var query = await _queryRepo.GetQueryByIdAsync(model.QueryID);
            if (query == null || query.Status != "Open")
            {
                TempData["ErrorMessage"] = "This tuition query is no longer open for applications.";
                return RedirectToAction(nameof(Dashboard));
            }

            if (await _appRepo.HasTeacherAppliedAsync(model.QueryID, current.Value.teacher.TeacherID))
            {
                TempData["ErrorMessage"] = "You have already applied for this tuition query.";
                return RedirectToAction(nameof(Dashboard));
            }

            if (!ModelState.IsValid)
            {
                model.Query = query;
                return View(model);
            }

            try
            {
                await _appRepo.CreateApplicationAsync(model.QueryID, current.Value.teacher.TeacherID, model.Message);
                TempData["SuccessMessage"] = "Your application has been submitted successfully to the parent!";
                return RedirectToAction(nameof(Dashboard));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Application submission failed: " + ex.Message);
                model.Query = query;
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToAction("Login", "Account");

            var model = await _userRepo.GetTeacherProfileAsync(userId);
            if (model == null) return RedirectToAction("Login", "Account");

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(TeacherProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 4: Business Logic & Controllers</span>
    <span style="float: right;"><strong>Page 27 of 35</strong></span>
  </p>
</div>

### Page 27 of 35: Controllers/AdminController.cs
- **Module:** Module 4: Business Logic & Controllers
- **Component Description:** System Administration Controller - Platform Oversight, Statistics, and Content Moderation
- **Technical Implementation Notes:** Guarded with [Authorize(Roles = 'Admin')]. Aggregates platform statistics and enables moderation with safety locks on admin accounts.

``csharp
using System.Security.Claims;
using HomeTuitionConnect.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeTuitionConnect.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminRepository _adminRepo;
        private readonly IUserRepository _userRepo;
        private readonly ITuitionQueryRepository _queryRepo;

        public AdminController(
            IAdminRepository adminRepo,
            IUserRepository userRepo,
            ITuitionQueryRepository queryRepo)
        {
            _adminRepo = adminRepo;
            _userRepo = userRepo;
            _queryRepo = queryRepo;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdStr, out int currentAdminId);

            var model = await _adminRepo.GetAdminDashboardDataAsync(currentAdminId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdStr, out int currentAdminId) && currentAdminId == userId)
            {
                TempData["ErrorMessage"] = "Security Protection: You cannot delete your own active administrator account.";
                return RedirectToAction(nameof(Dashboard));
            }

            var success = await _userRepo.DeleteUserAsync(userId);
            if (success)
            {
                TempData["SuccessMessage"] = $"User (ID: #{userId}) and all associated records have been removed successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = $"User with ID #{userId} could not be found.";
            }

            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteQuery(int queryId)
        {
            var success = await _queryRepo.DeleteQueryAsync(queryId);
            if (success)
            {
                TempData["SuccessMessage"] = $"Tuition query #{queryId} and related applications have been deleted.";
            }
            else
            {
                TempData["ErrorMessage"] = $"Tuition query #{queryId} could not be found.";
            }

            return RedirectToAction(nameof(Dashboard));
        }
    }
}
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 4: Business Logic & Controllers</span>
    <span style="float: right;"><strong>Page 28 of 35</strong></span>
  </p>
</div>

### Page 28 of 35: Controllers/HomeController.cs
- **Module:** Module 4: Business Logic & Controllers
- **Component Description:** Public Portal Controller - Real-time Statistics, Featured Query Feed, and Security Handlers
- **Technical Implementation Notes:** Serves the responsive landing page with live platform statistics, smart redirects for authenticated users, and handles access denied.

``csharp
using System.Diagnostics;
using HomeTuitionConnect.Data;
using HomeTuitionConnect.Models;
using HomeTuitionConnect.Models.ViewModels;
using HomeTuitionConnect.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HomeTuitionConnect.Controllers
{
    public class HomeController : Controller
    {
        private readonly IDatabaseHelper _db;
        private readonly ITuitionQueryRepository _queryRepo;

        public HomeController(IDatabaseHelper db, ITuitionQueryRepository queryRepo)
        {
            _db = db;
            _queryRepo = queryRepo;
        }

        public async Task<IActionResult> Index()
        {
            // If already authenticated, redirect to role dashboard
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Parent")) return RedirectToAction("Dashboard", "Parent");
                if (User.IsInRole("Teacher")) return RedirectToAction("Dashboard", "Teacher");
                if (User.IsInRole("Admin")) return RedirectToAction("Dashboard", "Admin");
            }

            var model = new LandingPageViewModel();

            const string statsSql = @"
                SELECT 
                    (SELECT COUNT(*) FROM Users WHERE Role = 'Teacher') AS TotalTutors,
                    (SELECT COUNT(*) FROM Users WHERE Role = 'Parent') AS TotalParents,
                    (SELECT COUNT(*) FROM TuitionQueries WHERE Status = 'Open') AS OpenQueries,
                    (SELECT COUNT(*) FROM Applications) AS TotalApplications;";

            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = statsSql;
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                model.TotalTutors = reader.GetInt32(reader.GetOrdinal("TotalTutors"));
                model.TotalParents = reader.GetInt32(reader.GetOrdinal("TotalParents"));
                model.OpenQueries = reader.GetInt32(reader.GetOrdinal("OpenQueries"));
                model.TotalApplications = reader.GetInt32(reader.GetOrdinal("TotalApplications"));
            }

            model.FeaturedQueries = await _queryRepo.GetFeaturedQueriesAsync(6);

            return View(model);
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 5: Presentation Layer (Razor Views & Frontend UI)</span>
    <span style="float: right;"><strong>Page 29 of 35</strong></span>
  </p>
</div>

### Page 29 of 35: Views/Shared/_Layout.cshtml (Part 1)
- **Module:** Module 5: Presentation Layer (Razor Views & Frontend UI)
- **Component Description:** Master Layout Template - Responsive Navigation Bar and Role-Aware Conditional Menus
- **Technical Implementation Notes:** Provides consistent styling with Bootstrap 5, Bootstrap Icons, and dynamically alters navigation based on User.IsInRole.

``html
@using System.Security.Claims
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>@ViewData["Title"] - Home Tuition Connect</title>
    <!-- Google Fonts -->
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap" rel="stylesheet">
    <!-- Bootstrap 5 CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-QWTKZyjpPEjISv5WaRU9OFeRpok6YctnYmDr5pNlyT2bRjXh0JMhjY6hW+ALEwIH" crossorigin="anonymous">
    <!-- Bootstrap Icons -->
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css">
    <!-- Site Styles -->
    <link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />
</head>
<body class="d-flex flex-column min-vh-100 bg-light">
    <!-- Navigation Bar -->
    <header>
        <nav class="navbar navbar-expand-lg navbar-dark bg-dark-navy shadow-sm sticky-top">
            <div class="container">
                <a class="navbar-brand d-flex align-items-center gap-2 fw-bold" asp-area="" asp-controller="Home" asp-action="Index">
                    <div class="brand-icon bg-primary text-white rounded-3 d-flex align-items-center justify-content-center">
                        <i class="bi bi-mortarboard-fill fs-5"></i>
                    </div>
                    <span>HomeTuition<span class="text-primary-accent">Connect</span></span>
                </a>
                <button class="navbar-toggler border-0" type="button" data-bs-toggle="collapse" data-bs-target="#navbarMain" aria-controls="navbarMain" aria-expanded="false" aria-label="Toggle navigation">
                    <span class="navbar-toggler-icon"></span>
                </button>

                <div class="collapse navbar-collapse" id="navbarMain">
                    <ul class="navbar-nav me-auto mb-2 mb-lg-0">
                        <li class="nav-nav-item">
                            <a class="nav-link text-white-50 hover-white px-3" asp-controller="Home" asp-action="Index">
                                <i class="bi bi-house-door me-1"></i> Home
                            </a>
                        </li>
                        @if (User.Identity?.IsAuthenticated == true)
                        {
                            @if (User.IsInRole("Parent"))
                            {
                                <li class="nav-item">
                                    <a class="nav-link text-white-50 hover-white px-3" asp-controller="Parent" asp-action="Dashboard">
                                        <i class="bi bi-grid-1x2-fill me-1 text-primary-accent"></i> Parent Dashboard
                                    </a>
                                </li>
                                <li class="nav-item">
                                    <a class="nav-link text-white-50 hover-white px-3" asp-controller="Parent" asp-action="PostQuery">
                                        <i class="bi bi-plus-circle-fill me-1 text-success"></i> Post Tuition Query
                                    </a>
                                </li>
                            }
                            else if (User.IsInRole("Teacher"))
                            {
                                <li class="nav-item">
                                    <a class="nav-link text-white-50 hover-white px-3" asp-controller="Teacher" asp-action="Dashboard">
                                        <i class="bi bi-search me-1 text-info"></i> Browse Queries & Dashboard
                                    </a>
                                </li>
                                <li class="nav-item">
                                    <a class="nav-link text-white-50 hover-white px-3" asp-controller="Teacher" asp-action="Profile">
                                        <i class="bi bi-person-badge-fill me-1 text-warning"></i> Tutor Profile
                                    </a>
                                </li>
                            }
                            else if (User.IsInRole("Admin"))
                            {
                                <li class="nav-item">
                                    <a class="nav-link text-white-50 hover-white px-3" asp-controller="Admin" asp-action="Dashboard">
                                        <i class="bi bi-shield-check me-1 text-danger"></i> Admin Dashboard
                                    </a>
                                </li>
                            }
                        }
                    </ul>

                    <div class="d-flex align-items-center gap-3">
                        @if (User.Identity?.IsAuthenticated == true)
                        {
                            var role = User.FindFirstValue(ClaimTypes.Role);
                            var roleBadgeClass = role switch
                            {
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 5: Presentation Layer (Razor Views & Frontend UI)</span>
    <span style="float: right;"><strong>Page 30 of 35</strong></span>
  </p>
</div>

### Page 30 of 35: Views/Shared/_Layout.cshtml (Part 2)
- **Module:** Module 5: Presentation Layer (Razor Views & Frontend UI)
- **Component Description:** Master Layout Template - Toast Alerts, User Authentication Pill, and Unified Footer
- **Technical Implementation Notes:** Renders TempData notification toasts (SuccessMessage / ErrorMessage) and standardizes responsive layout scripts.

``html
                                "Admin" => "bg-danger text-white",
                                "Teacher" => "bg-warning text-dark",
                                "Parent" => "bg-primary text-white",
                                _ => "bg-secondary text-white"
                            };

                            <div class="d-flex align-items-center gap-2 user-pill px-3 py-1 bg-white bg-opacity-10 rounded-pill border border-white border-opacity-10 text-white">
                                <i class="bi bi-person-circle fs-5 text-white-50"></i>
                                <span class="fw-semibold small">@User.Identity.Name</span>
                                <span class="badge @roleBadgeClass px-2 py-1 rounded-pill small">@role</span>
                            </div>

                            <form asp-controller="Account" asp-action="Logout" method="post" class="d-inline m-0">
                                @Html.AntiForgeryToken()
                                <button type="submit" class="btn btn-outline-light btn-sm rounded-pill px-3">
                                    <i class="bi bi-box-arrow-right me-1"></i> Logout
                                </button>
                            </form>
                        }
                        else
                        {
                            <a asp-controller="Account" asp-action="Login" class="btn btn-outline-light btn-sm rounded-pill px-3">
                                <i class="bi bi-box-arrow-in-right me-1"></i> Sign In
                            </a>
                            <a asp-controller="Account" asp-action="Register" class="btn btn-primary btn-sm rounded-pill px-3 shadow-sm">
                                <i class="bi bi-person-plus-fill me-1"></i> Get Started
                            </a>
                        }
                    </div>
                </div>
            </div>
        </nav>
    </header>

    <!-- Global Dismissible Alerts -->
    <main role="main" class="flex-grow-1">
        <div class="container mt-3">
            @if (TempData["SuccessMessage"] != null)
            {
                <div class="alert alert-success alert-dismissible fade show shadow-sm border-0 d-flex align-items-center" role="alert">
                    <i class="bi bi-check-circle-fill fs-5 me-2 text-success"></i>
                    <div>@TempData["SuccessMessage"]</div>
                    <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
                </div>
            }
            @if (TempData["ErrorMessage"] != null)
            {
                <div class="alert alert-danger alert-dismissible fade show shadow-sm border-0 d-flex align-items-center" role="alert">
                    <i class="bi bi-exclamation-triangle-fill fs-5 me-2 text-danger"></i>
                    <div>@TempData["ErrorMessage"]</div>
                    <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
                </div>
            }
        </div>

        @RenderBody()
    </main>

    <!-- Modern Footer -->
    <footer class="bg-dark text-white-50 py-4 mt-auto border-top border-secondary border-opacity-25">
        <div class="container">
            <div class="row align-items-center gy-3">
                <div class="col-md-6 text-center text-md-start">
                    <div class="d-flex align-items-center justify-content-center justify-content-md-start gap-2 mb-1">
                        <i class="bi bi-mortarboard-fill text-primary-accent"></i>
                        <span class="text-white fw-bold">Home Tuition Connect</span>
                    </div>
                    <p class="small mb-0 text-white-50">Empowering student success by connecting verified local home tutors with caring parents.</p>
                </div>
                <div class="col-md-6 text-center text-md-end small">
                    <div class="d-flex justify-content-center justify-content-md-end gap-3 mb-1">
                        <span class="text-light"><i class="bi bi-shield-check text-success me-1"></i>Evaluation Demo</span>
                        <span class="text-muted">|</span>
                        <a asp-controller="Account" asp-action="Login" class="text-white-50 text-decoration-none hover-white">Admin Demo Login</a>
                    </div>
                    <span class="text-secondary">&copy; @DateTime.Now.Year Home Tuition Connect Platform. Built with ASP.NET Core MVC & SQLite.</span>
                </div>
            </div>
        </div>
    </footer>

    <!-- jQuery & Bootstrap 5 Bundle JS CDN -->
    <script src="https://code.jquery.com/jquery-3.7.1.min.js" integrity="sha256-/JqT3SQfawRcv/BIHPThkBvs0OEvtFFmqPF/lYI/Cxo=" crossorigin="anonymous"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js" integrity="sha384-YvpcrYf0tY3lHB60NNkmXc5s9fDVZLESaAA55NDzOxhy9GkcIdslK1eN7N6jIeHz" crossorigin="anonymous"></script>
    <script src="~/js/site.js" asp-append-version="true"></script>
    @await RenderSectionAsync("Scripts", required: false)
</body>
</html>
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 5: Presentation Layer (Razor Views & Frontend UI)</span>
    <span style="float: right;"><strong>Page 31 of 35</strong></span>
  </p>
</div>

### Page 31 of 35: Views/Account/Login.cshtml
- **Module:** Module 5: Presentation Layer (Razor Views & Frontend UI)
- **Component Description:** Authentication Interface - Modern Card-based Login UI with Demo Quick-Fill Credentials
- **Technical Implementation Notes:** Implements AntiForgeryToken protection, floating form fields, and client-side validation triggers.

``html
@model HomeTuitionConnect.Models.ViewModels.LoginViewModel
@{
    ViewData["Title"] = "Sign In";
}

<div class="container py-5">
    <div class="auth-card">
        <div class="card border-0 shadow rounded-4 overflow-hidden bg-white">
            <div class="card-header bg-dark-navy text-white text-center py-4 border-0">
                <div class="brand-icon bg-primary text-white rounded-3 d-inline-flex align-items-center justify-content-center mb-2">
                    <i class="bi bi-mortarboard-fill fs-5"></i>
                </div>
                <h4 class="fw-bold mb-1">Welcome Back</h4>
                <p class="text-white-50 small mb-0">Sign in to your Home Tuition Connect account</p>
            </div>

            <div class="card-body p-4 p-md-5">
                <form asp-action="Login" method="post" novalidate>
                    @Html.AntiForgeryToken()
                    <input type="hidden" asp-for="ReturnUrl" />

                    <div asp-validation-summary="ModelOnly" class="alert alert-danger small py-2" role="alert"></div>

                    <div class="mb-3">
                        <label asp-for="Email" class="form-label fw-semibold small text-muted">Email Address</label>
                        <div class="input-group">
                            <span class="input-group-text bg-light border-end-0 text-muted"><i class="bi bi-envelope"></i></span>
                            <input asp-for="Email" id="emailInput" class="form-control border-start-0" placeholder="name@example.com" autofocus />
                        </div>
                        <span asp-validation-for="Email" class="text-danger small"></span>
                    </div>

                    <div class="mb-4">
                        <div class="d-flex justify-content-between align-items-center mb-1">
                            <label asp-for="Password" class="form-label fw-semibold small text-muted mb-0">Password</label>
                        </div>
                        <div class="input-group">
                            <span class="input-group-text bg-light border-end-0 text-muted"><i class="bi bi-lock"></i></span>
                            <input asp-for="Password" id="passwordInput" class="form-control border-start-0" placeholder="â€¢â€¢â€¢â€¢â€¢â€¢â€¢â€¢" />
                        </div>
                        <span asp-validation-for="Password" class="text-danger small"></span>
                    </div>

                    <button type="submit" class="btn btn-primary w-100 py-2 rounded-pill fw-semibold shadow-sm mb-3">
                        <i class="bi bi-box-arrow-in-right me-1"></i> Sign In
                    </button>

                    <div class="text-center small text-muted">
                        Don't have an account yet? 
                        <a asp-action="Register" class="text-primary text-decoration-none fw-semibold">Register here</a>
                    </div>
                </form>

                <!-- Fast Demo Helper Buttons for Quick Evaluation -->
                <div class="mt-4 pt-3 border-top">
                    <span class="d-block small text-muted text-center mb-2 fw-semibold">Quick Demo Fill:</span>
                    <div class="d-flex flex-wrap gap-2 justify-content-center">
                        <button type="button" class="btn btn-sm btn-outline-danger rounded-pill" onclick="fillCredentials('admin@hometuition.com', 'Admin@123')">
                            Admin Demo
                        </button>
                        <button type="button" class="btn btn-sm btn-outline-primary rounded-pill" onclick="fillCredentials('parent@hometuition.com', 'Parent@123')">
                            Parent Demo
                        </button>
                        <button type="button" class="btn btn-sm btn-outline-warning text-dark rounded-pill" onclick="fillCredentials('priya.maths@hometuition.com', 'Teacher@123')">
                            Teacher Demo
                        </button>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
    <script>
        function fillCredentials(email, pwd) {
            document.getElementById('emailInput').value = email;
            document.getElementById('passwordInput').value = pwd;
        }
    </script>
}
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 5: Presentation Layer (Razor Views & Frontend UI)</span>
    <span style="float: right;"><strong>Page 32 of 35</strong></span>
  </p>
</div>

### Page 32 of 35: Views/Account/Register.cshtml
- **Module:** Module 5: Presentation Layer (Razor Views & Frontend UI)
- **Component Description:** Registration Interface - Dynamic Role Switcher (Parent vs Teacher) with Form Validation
- **Technical Implementation Notes:** Dynamic UI switching allowing users to register as Parent or Teacher, showing relevant input fields dynamically.

``html
@model HomeTuitionConnect.Models.ViewModels.RegisterViewModel
@{
    ViewData["Title"] = "Create Account";
}

<div class="container py-5">
    <div class="auth-card-wide">
        <div class="card border-0 shadow rounded-4 overflow-hidden bg-white">
            <div class="card-header bg-dark-navy text-white text-center py-4 border-0">
                <div class="brand-icon bg-primary text-white rounded-3 d-inline-flex align-items-center justify-content-center mb-2">
                    <i class="bi bi-mortarboard-fill fs-5"></i>
                </div>
                <h4 class="fw-bold mb-1">Create an Account</h4>
                <p class="text-white-50 small mb-0">Join Home Tuition Connect as a Parent or Tutor</p>
            </div>

            <div class="card-body p-4 p-md-5">
                <form asp-action="Register" method="post" id="registerForm">
                    @Html.AntiForgeryToken()

                    <div asp-validation-summary="ModelOnly" class="alert alert-danger small py-2" role="alert"></div>

                    <!-- Step 1: Role Selection -->
                    <div class="mb-4 p-3 bg-light rounded-3 border">
                        <label asp-for="Role" class="form-label fw-bold text-dark small text-uppercase mb-2">
                            <i class="bi bi-person-check-fill text-primary me-1"></i> I want to register as:
                        </label>
                        <select asp-for="Role" id="roleSelect" class="form-select form-select-lg fw-semibold">
                            <option value="Parent">Parent (Looking for a Home Tutor for my child)</option>
                            <option value="Teacher">Teacher / Tutor (Offering home tutoring services)</option>
                        </select>
                        <span asp-validation-for="Role" class="text-danger small"></span>
                    </div>

                    <!-- Step 2: Basic Account Details -->
                    <h6 class="fw-bold text-secondary text-uppercase small tracking-wide mb-3">
                        <i class="bi bi-person-badge me-1"></i> Account Credentials
                    </h6>
                    <div class="row g-3 mb-4">
                        <div class="col-md-6">
                            <label asp-for="Name" class="form-label fw-semibold small text-muted">Full Name *</label>
                            <div class="input-group">
                                <span class="input-group-text bg-light text-muted"><i class="bi bi-person"></i></span>
                                <input asp-for="Name" class="form-control" placeholder="e.g. Ramesh Kumar" />
                            </div>
                            <span asp-validation-for="Name" class="text-danger small"></span>
                        </div>

                        <div class="col-md-6">
                            <label asp-for="Email" class="form-label fw-semibold small text-muted">Email Address *</label>
                            <div class="input-group">
                                <span class="input-group-text bg-light text-muted"><i class="bi bi-envelope"></i></span>
                                <input asp-for="Email" class="form-control" placeholder="name@example.com" />
                            </div>
                            <span asp-validation-for="Email" class="text-danger small"></span>
                        </div>

                        <div class="col-md-6">
                            <label asp-for="Phone" class="form-label fw-semibold small text-muted">Phone Number *</label>
                            <div class="input-group">
                                <span class="input-group-text bg-light text-muted"><i class="bi bi-telephone"></i></span>
                                <input asp-for="Phone" class="form-control" placeholder="+91 98765 43210" />
                            </div>
                            <span asp-validation-for="Phone" class="text-danger small"></span>
                        </div>

                        <div class="col-md-6">
                            <label asp-for="Password" class="form-label fw-semibold small text-muted">Password *</label>
                            <div class="input-group">
                                <span class="input-group-text bg-light text-muted"><i class="bi bi-lock"></i></span>
                                <input asp-for="Password" class="form-control" placeholder="Min. 6 characters" />
                            </div>
                            <span asp-validation-for="Password" class="text-danger small"></span>
                        </div>

                        <div class="col-md-6">
                            <label asp-for="ConfirmPassword" class="form-label fw-semibold small text-muted">Confirm Password *</label>
                            <div class="input-group">
                                <span class="input-group-text bg-light text-muted"><i class="bi bi-lock-fill"></i></span>
                                <input asp-for="ConfirmPassword" class="form-control" placeholder="Re-type password" />
                            </div>
                            <span asp-validation-for="ConfirmPassword" class="text-danger small"></span>
                        </div>
                    </div>

                    <!-- Step 3A: Parent Specific Fields -->
                    <div id="parentFieldsSection" class="mb-4">
                        <div class="border-top pt-3">
                            <h6 class="fw-bold text-primary text-uppercase small tracking-wide mb-3">
                                <i class="bi bi-house-door me-1"></i> Parent Profile Details
                            </h6>
                            <div class="mb-3">
                                <label asp-for="Address" class="form-label fw-semibold small text-muted">Residential Address / Locality *</label>
                                <textarea asp-for="Address" class="form-control" rows="2" placeholder="e.g. House No. 204, Green Avenue, Sector 21, Gurugram"></textarea>
                                <span asp-validation-for="Address" class="text-danger small"></span>
                                <div class="form-text small">Your exact address is kept private and only revealed to a tutor once you accept their application.</div>
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 5: Presentation Layer (Razor Views & Frontend UI)</span>
    <span style="float: right;"><strong>Page 33 of 35</strong></span>
  </p>
</div>

### Page 33 of 35: Views/Parent/PostQuery.cshtml
- **Module:** Module 5: Presentation Layer (Razor Views & Frontend UI)
- **Component Description:** Parent Portal - Tuition Requirement Creation Form with Subject and Schedule Selectors
- **Technical Implementation Notes:** Form enabling parents to post tutoring needs with subject selection, class levels, budget input, and timing preferences.

``html
@model HomeTuitionConnect.Models.ViewModels.PostQueryViewModel
@{
    ViewData["Title"] = "Post Tuition Query";
}

<div class="container py-5">
    <div class="auth-card-wide">
        <div class="card border-0 shadow rounded-4 overflow-hidden bg-white">
            <div class="card-header bg-dark-navy text-white text-center py-4 border-0">
                <div class="brand-icon bg-primary text-white rounded-3 d-inline-flex align-items-center justify-content-center mb-2">
                    <i class="bi bi-pencil-square fs-5"></i>
                </div>
                <h4 class="fw-bold mb-1">Post a Tuition Requirement</h4>
                <p class="text-white-50 small mb-0">Describe your child's tutoring needs to attract qualified home tutors</p>
            </div>

            <div class="card-body p-4 p-md-5">
                <form asp-action="PostQuery" method="post">
                    @Html.AntiForgeryToken()

                    <div asp-validation-summary="ModelOnly" class="alert alert-danger small py-2" role="alert"></div>

                    <div class="row g-3 mb-4">
                        <div class="col-md-6">
                            <label asp-for="Class" class="form-label fw-semibold small text-muted">Class / Grade *</label>
                            <div class="input-group">
                                <span class="input-group-text bg-light text-muted"><i class="bi bi-mortarboard"></i></span>
                                <input asp-for="Class" class="form-control" placeholder="e.g. Class 10 (CBSE) or Grade 8" autofocus />
                            </div>
                            <span asp-validation-for="Class" class="text-danger small"></span>
                        </div>

                        <div class="col-md-6">
                            <label asp-for="Subject" class="form-label fw-semibold small text-muted">Subject(s) Needed *</label>
                            <div class="input-group">
                                <span class="input-group-text bg-light text-muted"><i class="bi bi-book"></i></span>
                                <input asp-for="Subject" class="form-control" placeholder="e.g. Mathematics & Science" />
                            </div>
                            <span asp-validation-for="Subject" class="text-danger small"></span>
                        </div>

                        <div class="col-md-6">
                            <label asp-for="Location" class="form-label fw-semibold small text-muted">Locality / Area *</label>
                            <div class="input-group">
                                <span class="input-group-text bg-light text-muted"><i class="bi bi-geo-alt"></i></span>
                                <input asp-for="Location" class="form-control" placeholder="e.g. Sector 14, Gurugram" />
                            </div>
                            <span asp-validation-for="Location" class="text-danger small"></span>
                        </div>

                        <div class="col-md-6">
                            <label asp-for="Budget" class="form-label fw-semibold small text-muted">Monthly Budget (â‚¹) *</label>
                            <div class="input-group">
                                <span class="input-group-text bg-light text-muted">â‚¹</span>
                                <input asp-for="Budget" class="form-control" type="number" step="100" placeholder="e.g. 7500" />
                            </div>
                            <span asp-validation-for="Budget" class="text-danger small"></span>
                        </div>

                        <div class="col-12">
                            <label asp-for="PreferredTime" class="form-label fw-semibold small text-muted">Preferred Days & Timings *</label>
                            <div class="input-group">
                                <span class="input-group-text bg-light text-muted"><i class="bi bi-clock"></i></span>
                                <input asp-for="PreferredTime" class="form-control" placeholder="e.g. Mon-Wed-Fri, 5:00 PM - 6:30 PM" />
                            </div>
                            <span asp-validation-for="PreferredTime" class="text-danger small"></span>
                        </div>

                        <div class="col-12">
                            <label asp-for="Description" class="form-label fw-semibold small text-muted">Specific Requirements / Focus Areas (Optional)</label>
                            <textarea asp-for="Description" class="form-control" rows="4" placeholder="Mention syllabus (CBSE/ICSE/State), student weak points, preparation goals, or expectations from the tutor..."></textarea>
                            <span asp-validation-for="Description" class="text-danger small"></span>
                        </div>
                    </div>

                    <div class="d-flex gap-3">
                        <button type="submit" class="btn btn-primary rounded-pill px-4 py-2 flex-grow-1 shadow-sm fw-semibold">
                            <i class="bi bi-check-circle-fill me-1"></i> Publish Tuition Requirement
                        </button>
                        <a asp-action="Dashboard" class="btn btn-outline-secondary rounded-pill px-4 py-2">
                            Cancel
                        </a>
                    </div>
                </form>
            </div>
        </div>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 5: Presentation Layer (Razor Views & Frontend UI)</span>
    <span style="float: right;"><strong>Page 34 of 35</strong></span>
  </p>
</div>

### Page 34 of 35: Views/Teacher/Apply.cshtml
- **Module:** Module 5: Presentation Layer (Razor Views & Frontend UI)
- **Component Description:** Teacher Portal - Proposal Pitch Submission Form with Requirement Overview
- **Technical Implementation Notes:** Displays the tuition query summary and provides a message area for teachers to submit customized tutoring pitches.

``html
@model HomeTuitionConnect.Models.ViewModels.ApplyQueryViewModel
@{
    ViewData["Title"] = "Apply for Tuition Requirement";
}

<div class="container py-5">
    <div class="auth-card-wide">
        <div class="card border-0 shadow rounded-4 overflow-hidden bg-white">
            <div class="card-header bg-dark-navy text-white text-center py-4 border-0">
                <div class="brand-icon bg-primary text-white rounded-3 d-inline-flex align-items-center justify-content-center mb-2">
                    <i class="bi bi-send-fill fs-5"></i>
                </div>
                <h4 class="fw-bold mb-1">Submit Tutor Application</h4>
                <p class="text-white-50 small mb-0">Apply to provide home tuition for this parent requirement</p>
            </div>

            <div class="card-body p-4 p-md-5">
                <!-- Query Details Summary Box -->
                @if (Model.Query != null)
                {
                    <div class="p-4 bg-light rounded-4 border mb-4">
                        <div class="d-flex flex-wrap justify-content-between align-items-center mb-2">
                            <span class="badge badge-status-open px-3 py-1 rounded-pill small">
                                Requirement #@Model.Query.QueryID
                            </span>
                            <span class="fs-5 fw-bold text-success">
                                â‚¹@Model.Query.Budget.ToString("N0") <span class="fs-6 text-muted fw-normal">/ month</span>
                            </span>
                        </div>

                        <h4 class="fw-bold text-dark mb-1">@Model.Query.Class - <span class="text-primary">@Model.Query.Subject</span></h4>
                        
                        <div class="row g-2 mt-2 pt-2 border-top text-muted small">
                            <div class="col-md-6">
                                <i class="bi bi-geo-alt-fill text-danger me-1"></i> <strong>Location:</strong> @Model.Query.Location
                            </div>
                            <div class="col-md-6">
                                <i class="bi bi-clock-fill text-secondary me-1"></i> <strong>Timings:</strong> @Model.Query.PreferredTime
                            </div>
                        </div>

                        @if (!string.IsNullOrWhiteSpace(Model.Query.Description))
                        {
                            <div class="mt-3 p-3 bg-white rounded-3 border small">
                                <strong>Parent's Requirements:</strong> @Model.Query.Description
                            </div>
                        }
                    </div>
                }

                <!-- Application Form -->
                <form asp-action="Apply" method="post">
                    @Html.AntiForgeryToken()
                    <input type="hidden" asp-for="QueryID" />

                    <div asp-validation-summary="ModelOnly" class="alert alert-danger small py-2" role="alert"></div>

                    <div class="mb-4">
                        <label asp-for="Message" class="form-label fw-bold text-dark small text-uppercase">
                            <i class="bi bi-chat-left-dots-fill text-primary me-1"></i> Your Application Pitch to the Parent *
                        </label>
                        <textarea asp-for="Message" class="form-control" rows="5" placeholder="Explain your educational background, relevant teaching experience in these subjects, methodology, and why you are the best fit for this student..."></textarea>
                        <span asp-validation-for="Message" class="text-danger small"></span>
                        <div class="form-text small">
                            <i class="bi bi-shield-lock me-1"></i> Your profile qualifications and expected fees are attached automatically to this proposal.
                        </div>
                    </div>

                    <div class="d-flex gap-3">
                        <button type="submit" class="btn btn-primary rounded-pill px-4 py-2 flex-grow-1 shadow-sm fw-semibold">
                            <i class="bi bi-send-fill me-1"></i> Submit Application to Parent
                        </button>
                        <a asp-action="Dashboard" class="btn btn-outline-secondary rounded-pill px-4 py-2">
                            Back to Dashboard
                        </a>
                    </div>
                </form>
            </div>
        </div>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
``

<div style="page-break-before: always; border-top: 2px dashed #999; padding-top: 15px; margin-top: 30px;">
  <p style="font-family: Arial, sans-serif; font-size: 11px; color: #555; text-transform: uppercase; margin-bottom: 4px;">
    <strong>Home Tuition Connect | BCA 5th Sem Mini Project Report</strong> &nbsp;&bull;&nbsp; 
    <span>Module 5: Presentation Layer (Razor Views & Frontend UI)</span>
    <span style="float: right;"><strong>Page 35 of 35</strong></span>
  </p>
</div>

### Page 35 of 35: Views/Teacher/Profile.cshtml & System Execution Guidelines
- **Module:** Module 5: Presentation Layer (Razor Views & Frontend UI)
- **Component Description:** Teacher Profile Management Interface and Project Report Build Instructions
- **Technical Implementation Notes:** Provides teacher profile editing UI and concludes the 35-page implementation report with build and execution instructions.

``html
@model HomeTuitionConnect.Models.ViewModels.TeacherProfileViewModel
@{
    ViewData["Title"] = "Tutor Profile";
}

<div class="container py-5">
    <div class="auth-card-wide">
        <div class="card border-0 shadow rounded-4 overflow-hidden bg-white">
            <div class="card-header bg-dark-navy text-white text-center py-4 border-0">
                <div class="brand-icon bg-warning text-dark rounded-3 d-inline-flex align-items-center justify-content-center mb-2">
                    <i class="bi bi-person-badge-fill fs-5"></i>
                </div>
                <h4 class="fw-bold mb-1">Tutor Profile & Availability</h4>
                <p class="text-white-50 small mb-0">Keep your teaching credentials and availability updated</p>
            </div>

            <div class="card-body p-4 p-md-5">
                <form asp-action="Profile" method="post">
                    @Html.AntiForgeryToken()
                    <input type="hidden" asp-for="TeacherID" />
                    <input type="hidden" asp-for="UserID" />

                    <div asp-validation-summary="ModelOnly" class="alert alert-danger small py-2" role="alert"></div>

                    <!-- Personal Information -->
                    <h6 class="fw-bold text-secondary text-uppercase small tracking-wide mb-3">
                        <i class="bi bi-person me-1"></i> Personal Information
                    </h6>
                    <div class="row g-3 mb-4">
                        <div class="col-md-6">
                            <label asp-for="Name" class="form-label fw-semibold small text-muted">Full Name *</label>
                            <input asp-for="Name" class="form-control" />
                            <span asp-validation-for="Name" class="text-danger small"></span>
                        </div>

                        <div class="col-md-6">
                            <label asp-for="Email" class="form-label fw-semibold small text-muted">Email Address (Login ID)</label>
                            <input asp-for="Email" class="form-control bg-light" readonly />
                            <div class="form-text small">Email cannot be modified.</div>
                        </div>

                        <div class="col-md-6">
                            <label asp-for="Phone" class="form-label fw-semibold small text-muted">Contact Phone Number *</label>
                            <input asp-for="Phone" class="form-control" />
                            <span asp-validation-for="Phone" class="text-danger small"></span>
                        </div>

                        <div class="col-md-6">
                            <label asp-for="Location" class="form-label fw-semibold small text-muted">Preferred Teaching Locations *</label>
                            <input asp-for="Location" class="form-control" />
                            <span asp-validation-for="Location" class="text-danger small"></span>

/*
 * ===============================================================
 * SYSTEM BUILD & RUN DIRECTIVES (ACADEMIC VERIFICATION)
 * ===============================================================
 * Framework: .NET 10.0 (ASP.NET Core MVC)
 * Database Engine: SQLite (HomeTuitionConnect.db)
 * Commands:
 *   1. Restore Dependencies: dotnet restore
 *   2. Build Project:        dotnet build
 *   3. Launch Application:   dotnet run
 * Default Admin: admin@hometuition.com / Admin@123
 * ===============================================================
 */
``

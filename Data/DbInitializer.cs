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

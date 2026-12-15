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
                    cmd.Parameters.AddWithValue("@Qualification", model.Qualification.Trim());
                    cmd.Parameters.AddWithValue("@Subjects", model.Subjects.Trim());
                    cmd.Parameters.AddWithValue("@Experience", model.Experience.Trim());
                    cmd.Parameters.AddWithValue("@Location", model.Location.Trim());
                    cmd.Parameters.AddWithValue("@Fees", model.Fees);
                    cmd.Parameters.AddWithValue("@Availability", model.Availability.Trim());
                    cmd.Parameters.AddWithValue("@TeacherID", model.TeacherID);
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

        public async Task<List<AdminUserRowViewModel>> GetAllUsersWithDetailsAsync()
        {
            const string sql = @"
                SELECT u.UserID, u.Name, u.Email, u.Phone, u.Role, u.CreatedAt,
                       CASE 
                           WHEN u.Role = 'Parent' THEN 'Address: ' || COALESCE(p.Address, 'N/A')
                           WHEN u.Role = 'Teacher' THEN 'Qual: ' || COALESCE(t.Qualification, 'N/A') || ' | Fees: ₹' || COALESCE(t.Fees, 0)
                           ELSE 'Full Admin Privileges'
                       END AS ExtraDetails
                FROM Users u
                LEFT JOIN Parents p ON u.UserID = p.UserID
                LEFT JOIN Teachers t ON u.UserID = t.UserID
                ORDER BY u.CreatedAt DESC;";

            return await _db.QueryAsync(sql, reader => new AdminUserRowViewModel
            {
                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                Phone = reader.GetString(reader.GetOrdinal("Phone")),
                Role = reader.GetString(reader.GetOrdinal("Role")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                ExtraDetails = reader.GetString(reader.GetOrdinal("ExtraDetails"))
            });
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            const string sql = "DELETE FROM Users WHERE UserID = @UserID;";
            var rows = await _db.ExecuteNonQueryAsync(sql, new { UserID = userId });
            return rows > 0;
        }
    }
}

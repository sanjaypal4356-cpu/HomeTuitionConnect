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
                AppliedDate = reader.GetDateTime(reader.GetOrdinal("AppliedDate")),
                TeacherName = reader.GetString(reader.GetOrdinal("TeacherName")),
                TeacherEmail = reader.GetString(reader.GetOrdinal("TeacherEmail")),
                TeacherPhone = reader.GetString(reader.GetOrdinal("TeacherPhone")),
                Qualification = reader.GetString(reader.GetOrdinal("Qualification")),
                Subjects = reader.GetString(reader.GetOrdinal("Subjects")),
                Experience = reader.GetString(reader.GetOrdinal("Experience")),
                Location = reader.GetString(reader.GetOrdinal("Location")),
                Fees = Convert.ToDecimal(reader.GetDouble(reader.GetOrdinal("Fees"))),
                Availability = reader.GetString(reader.GetOrdinal("Availability"))
            }, new { QueryID = queryId });
        }

        public async Task<List<TeacherApplicationTrackerViewModel>> GetApplicationsByTeacherIdAsync(int teacherId)
        {
            const string sql = @"
                SELECT a.ApplicationID, a.QueryID, a.Message, a.Status, a.AppliedDate,
                       q.Class, q.Subject, q.Location AS QueryLocation, q.Budget, q.PreferredTime,
                       u.Name AS ParentName,
                       CASE WHEN a.Status = 'Accepted' THEN u.Phone ELSE NULL END AS ParentPhone,
                       CASE WHEN a.Status = 'Accepted' THEN p.Address ELSE NULL END AS ParentAddress
                FROM Applications a
                INNER JOIN TuitionQueries q ON a.QueryID = q.QueryID
                INNER JOIN Parents p ON q.ParentID = p.ParentID
                INNER JOIN Users u ON p.UserID = u.UserID
                WHERE a.TeacherID = @TeacherID
                ORDER BY a.AppliedDate DESC;";

            return await _db.QueryAsync(sql, reader => new TeacherApplicationTrackerViewModel
            {
                ApplicationID = reader.GetInt32(reader.GetOrdinal("ApplicationID")),
                QueryID = reader.GetInt32(reader.GetOrdinal("QueryID")),
                Message = reader.GetString(reader.GetOrdinal("Message")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                AppliedDate = reader.GetDateTime(reader.GetOrdinal("AppliedDate")),
                Class = reader.GetString(reader.GetOrdinal("Class")),
                Subject = reader.GetString(reader.GetOrdinal("Subject")),
                QueryLocation = reader.GetString(reader.GetOrdinal("QueryLocation")),
                Budget = Convert.ToDecimal(reader.GetDouble(reader.GetOrdinal("Budget"))),
                PreferredTime = reader.GetString(reader.GetOrdinal("PreferredTime")),
                ParentName = reader.GetString(reader.GetOrdinal("ParentName")),
                ParentPhone = reader.IsDBNull(reader.GetOrdinal("ParentPhone")) ? null : reader.GetString(reader.GetOrdinal("ParentPhone")),
                ParentAddress = reader.IsDBNull(reader.GetOrdinal("ParentAddress")) ? null : reader.GetString(reader.GetOrdinal("ParentAddress"))
            }, new { TeacherID = teacherId });
        }

        public async Task<bool> AcceptApplicationAsync(int applicationId, int parentId)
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

        public async Task<bool> RejectApplicationAsync(int applicationId, int parentId)
        {
            const string sql = @"
                UPDATE Applications 
                SET Status = 'Rejected' 
                WHERE ApplicationID = @AppID 
                  AND QueryID IN (SELECT QueryID FROM TuitionQueries WHERE ParentID = @ParentID);";

            var rows = await _db.ExecuteNonQueryAsync(sql, new
            {
                AppID = applicationId,
                ParentID = parentId
            });

            return rows > 0;
        }

        public async Task<List<AdminApplicationRowViewModel>> GetAllApplicationsForAdminAsync()
        {
            const string sql = @"
                SELECT a.ApplicationID, a.QueryID, a.TeacherID, a.Message, a.Status, a.AppliedDate,
                       (q.Class || ' - ' || q.Subject) AS QueryTitle,
                       pu.Name AS ParentName,
                       tu.Name AS TeacherName, tu.Email AS TeacherEmail
                FROM Applications a
                INNER JOIN TuitionQueries q ON a.QueryID = q.QueryID
                INNER JOIN Parents p ON q.ParentID = p.ParentID
                INNER JOIN Users pu ON p.UserID = pu.UserID
                INNER JOIN Teachers t ON a.TeacherID = t.TeacherID
                INNER JOIN Users tu ON t.UserID = tu.UserID
                ORDER BY a.AppliedDate DESC;";

            return await _db.QueryAsync(sql, reader => new AdminApplicationRowViewModel
            {
                ApplicationID = reader.GetInt32(reader.GetOrdinal("ApplicationID")),
                QueryID = reader.GetInt32(reader.GetOrdinal("QueryID")),
                QueryTitle = reader.GetString(reader.GetOrdinal("QueryTitle")),
                ParentName = reader.GetString(reader.GetOrdinal("ParentName")),
                TeacherID = reader.GetInt32(reader.GetOrdinal("TeacherID")),
                TeacherName = reader.GetString(reader.GetOrdinal("TeacherName")),
                TeacherEmail = reader.GetString(reader.GetOrdinal("TeacherEmail")),
                Message = reader.GetString(reader.GetOrdinal("Message")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                AppliedDate = reader.GetDateTime(reader.GetOrdinal("AppliedDate"))
            });
        }

        public async Task<int> GetTotalApplicationsCountAsync()
        {
            const string sql = "SELECT COUNT(*) FROM Applications;";
            var count = await _db.ExecuteScalarAsync<long>(sql);
            return (int)count;
        }
    }
}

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
                Budget = Convert.ToDecimal(reader.GetDouble(reader.GetOrdinal("Budget"))),
                PreferredTime = reader.GetString(reader.GetOrdinal("PreferredTime")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                DatePosted = reader.GetDateTime(reader.GetOrdinal("DatePosted")),
                ParentName = reader.GetString(reader.GetOrdinal("ParentName")),
                ParentEmail = reader.GetString(reader.GetOrdinal("ParentEmail")),
                ApplicationCount = reader.GetInt32(reader.GetOrdinal("ApplicationCount"))
            });
        }

        public async Task<(int total, int open, int assigned, int closed)> GetCountsForParentAsync(int parentId)
        {
            const string sql = @"
                SELECT 
                    COUNT(*) AS Total,
                    COALESCE(SUM(CASE WHEN Status = 'Open' THEN 1 ELSE 0 END), 0) AS [Open],
                    COALESCE(SUM(CASE WHEN Status = 'Assigned' THEN 1 ELSE 0 END), 0) AS Assigned,
                    COALESCE(SUM(CASE WHEN Status = 'Closed' THEN 1 ELSE 0 END), 0) AS Closed
                FROM TuitionQueries 
                WHERE ParentID = @ParentID;";

            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.Parameters.AddWithValue("@ParentID", parentId);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return (
                    reader.GetInt32(reader.GetOrdinal("Total")),
                    reader.GetInt32(reader.GetOrdinal("Open")),
                    reader.GetInt32(reader.GetOrdinal("Assigned")),
                    reader.GetInt32(reader.GetOrdinal("Closed"))
                );
            }

            return (0, 0, 0, 0);
        }
    }
}

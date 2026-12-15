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
            {
                model.TotalUsers = reader.GetInt32(reader.GetOrdinal("TotalUsers"));
                model.TotalParents = reader.GetInt32(reader.GetOrdinal("TotalParents"));
                model.TotalTeachers = reader.GetInt32(reader.GetOrdinal("TotalTeachers"));
                model.OpenQueries = reader.GetInt32(reader.GetOrdinal("OpenQueries"));
                model.TotalQueries = reader.GetInt32(reader.GetOrdinal("TotalQueries"));
                model.TotalApplications = reader.GetInt32(reader.GetOrdinal("TotalApplications"));
            }

            model.Users = await _userRepo.GetAllUsersWithDetailsAsync();
            model.Queries = await _queryRepo.GetAllQueriesForAdminAsync();
            model.Applications = await _appRepo.GetAllApplicationsForAdminAsync();

            return model;
        }
    }
}

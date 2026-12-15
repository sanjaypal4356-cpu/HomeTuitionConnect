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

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

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId) || model.UserID != userId)
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                await _userRepo.UpdateTeacherProfileAsync(model);
                TempData["SuccessMessage"] = "Your profile information has been updated successfully!";
                return RedirectToAction(nameof(Profile));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Failed to update profile: " + ex.Message);
                return View(model);
            }
        }
    }
}

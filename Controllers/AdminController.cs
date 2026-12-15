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

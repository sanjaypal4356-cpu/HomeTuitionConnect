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

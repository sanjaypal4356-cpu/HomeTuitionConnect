using HomeTuitionConnect.Models.ViewModels;

namespace HomeTuitionConnect.Repositories
{
    public interface IAdminRepository
    {
        Task<AdminDashboardViewModel> GetAdminDashboardDataAsync(int currentAdminUserId);
    }
}

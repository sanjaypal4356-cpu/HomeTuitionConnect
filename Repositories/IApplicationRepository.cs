using HomeTuitionConnect.Models.ViewModels;

namespace HomeTuitionConnect.Repositories
{
    public interface IApplicationRepository
    {
        Task<int> CreateApplicationAsync(int queryId, int teacherId, string message);
        Task<bool> HasTeacherAppliedAsync(int queryId, int teacherId);
        Task<List<ApplicationApplicantViewModel>> GetApplicationsForQueryAsync(int queryId);
        Task<List<TeacherApplicationTrackerViewModel>> GetApplicationsByTeacherIdAsync(int teacherId);
        Task<bool> AcceptApplicationAsync(int applicationId, int parentId);
        Task<bool> RejectApplicationAsync(int applicationId, int parentId);
        Task<List<AdminApplicationRowViewModel>> GetAllApplicationsForAdminAsync();
        Task<int> GetTotalApplicationsCountAsync();
    }
}

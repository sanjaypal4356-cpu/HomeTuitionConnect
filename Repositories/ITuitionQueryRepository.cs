using HomeTuitionConnect.Models;
using HomeTuitionConnect.Models.ViewModels;

namespace HomeTuitionConnect.Repositories
{
    public interface ITuitionQueryRepository
    {
        Task<int> CreateQueryAsync(int parentId, PostQueryViewModel model);
        Task<TuitionQuery?> GetQueryByIdAsync(int queryId);
        Task<List<TuitionQuery>> GetQueriesByParentIdAsync(int parentId);
        Task<List<TeacherQueryCardViewModel>> GetOpenQueriesForTeacherAsync(string? searchClass, string? searchSubject, string? searchLocation, int teacherId);
        Task<bool> CloseQueryAsync(int queryId, int parentId);
        Task<bool> DeleteQueryAsync(int queryId);
        Task<List<TuitionQuery>> GetFeaturedQueriesAsync(int count);
        Task<List<AdminQueryRowViewModel>> GetAllQueriesForAdminAsync();
        Task<(int total, int open, int assigned, int closed)> GetCountsForParentAsync(int parentId);
    }
}

using HomeTuitionConnect.Models;
using HomeTuitionConnect.Models.ViewModels;

namespace HomeTuitionConnect.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(int userId);
        Task<int> RegisterUserAsync(RegisterViewModel model);
        Task<Parent?> GetParentByUserIdAsync(int userId);
        Task<Teacher?> GetTeacherByUserIdAsync(int userId);
        Task<TeacherProfileViewModel?> GetTeacherProfileAsync(int userId);
        Task<bool> UpdateTeacherProfileAsync(TeacherProfileViewModel model);
        Task<List<AdminUserRowViewModel>> GetAllUsersWithDetailsAsync();
        Task<bool> DeleteUserAsync(int userId);
        Task<bool> EmailExistsAsync(string email);
    }
}

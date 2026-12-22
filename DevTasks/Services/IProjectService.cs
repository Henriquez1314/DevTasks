using DevTasks.Models;

namespace DevTasks.Services
{
    public interface IProjectService
    {
        Task<IReadOnlyList<Project>> GetAllAsync();
        Task<Project?> GetByIdAsync(int id, bool includeTasks = false);
        Task<Project> CreateAsync(Project project);
        Task<bool> UpdateAsync(Project project);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}

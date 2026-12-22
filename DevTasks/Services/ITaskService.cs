using DevTasks.Models;
using DevTasks.Models.Enums;
using DevTasks.ViewModels;

namespace DevTasks.Services
{
    public interface ITaskService
    {
        Task<IReadOnlyList<TaskEntity>> GetAllAsync(TaskFilterViewModel? filter = null);
        Task<TaskEntity?> GetByIdAsync(int id);
        Task<TaskEntity> CreateAsync(TaskEntity task);
        Task<bool> UpdateAsync(TaskEntity task);
        Task<bool> UpdateStatusAsync(int id, TaskStatus status);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ProjectExistsAsync(int projectId);
    }
}

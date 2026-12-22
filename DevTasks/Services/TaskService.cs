using DevTasks.Data;
using DevTasks.Models;
using DevTasks.Models.Enums;
using DevTasks.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DevTasks.Services
{
    public class TaskService : ITaskService
    {
        private readonly DevTasksDbContext _db;

        public TaskService(DevTasksDbContext db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<TaskEntity>> GetAllAsync(TaskFilterViewModel? filter = null)
        {
            IQueryable<TaskEntity> query = _db.Tasks
                .AsNoTracking()
                .Include(t => t.Project);

            if (filter is not null)
            {
                if (!string.IsNullOrWhiteSpace(filter.Title))
                {
                    var title = filter.Title.Trim().ToLower();
                    query = query.Where(t => t.Title.ToLower().Contains(title));
                }

                if (filter.Status.HasValue)
                {
                    query = query.Where(t => t.Status == filter.Status.Value);
                }

                if (filter.Priority.HasValue)
                {
                    query = query.Where(t => t.Priority == filter.Priority.Value);
                }

                if (filter.ProjectId.HasValue)
                {
                    query = query.Where(t => t.ProjectId == filter.ProjectId.Value);
                }
            }

            return await query
                .OrderByDescending(t => t.CreatedAt)
                .ThenBy(t => t.Id)
                .ToListAsync();
        }

        public async Task<TaskEntity?> GetByIdAsync(int id)
        {
            return await _db.Tasks
                .AsNoTracking()
                .Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<TaskEntity> CreateAsync(TaskEntity task)
        {
            if (!await _db.Projects.AnyAsync(p => p.Id == task.ProjectId))
            {
                throw new InvalidOperationException("El proyecto seleccionado no existe.");
            }

            task.CreatedAt = DateTime.UtcNow;
            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();
            return task;
        }

        public async Task<bool> UpdateAsync(TaskEntity task)
        {
            var existing = await _db.Tasks.FindAsync(task.Id);
            if (existing is null)
            {
                return false;
            }

            if (!await _db.Projects.AnyAsync(p => p.Id == task.ProjectId))
            {
                throw new InvalidOperationException("El proyecto seleccionado no existe.");
            }

            existing.Title = task.Title;
            existing.Description = task.Description;
            existing.DueDate = task.DueDate;
            existing.Status = task.Status;
            existing.Priority = task.Priority;
            existing.ProjectId = task.ProjectId;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateStatusAsync(int id, TaskStatus status)
        {
            var existing = await _db.Tasks.FindAsync(id);
            if (existing is null)
            {
                return false;
            }

            existing.Status = status;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _db.Tasks.FindAsync(id);
            if (existing is null)
            {
                return false;
            }

            _db.Tasks.Remove(existing);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _db.Tasks.AnyAsync(t => t.Id == id);
        }

        public async Task<bool> ProjectExistsAsync(int projectId)
        {
            return await _db.Projects.AnyAsync(p => p.Id == projectId);
        }
    }
}

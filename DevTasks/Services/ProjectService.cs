using DevTasks.Data;
using DevTasks.Models;
using Microsoft.EntityFrameworkCore;

namespace DevTasks.Services
{
    public class ProjectService : IProjectService
    {
        private readonly DevTasksDbContext _db;

        public ProjectService(DevTasksDbContext db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<Project>> GetAllAsync()
        {
            return await _db.Projects
                .AsNoTracking()
                .Include(p => p.Tasks)
                .OrderByDescending(p => p.CreatedAt)
                .ThenBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Project?> GetByIdAsync(int id, bool includeTasks = false)
        {
            IQueryable<Project> query = _db.Projects;

            if (includeTasks)
            {
                query = query.Include(p => p.Tasks);
            }
            else
            {
                query = query.AsNoTracking();
            }

            return await query.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Project> CreateAsync(Project project)
        {
            project.CreatedAt = DateTime.UtcNow;
            _db.Projects.Add(project);
            await _db.SaveChangesAsync();
            return project;
        }

        public async Task<bool> UpdateAsync(Project project)
        {
            var existing = await _db.Projects.FindAsync(project.Id);
            if (existing is null)
            {
                return false;
            }

            existing.Name = project.Name;
            existing.Description = project.Description;
            existing.Status = project.Status;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _db.Projects.FindAsync(id);
            if (existing is null)
            {
                return false;
            }

            _db.Projects.Remove(existing);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _db.Projects.AnyAsync(p => p.Id == id);
        }
    }
}

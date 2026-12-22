using DevTasks.Data;
using DevTasks.Helpers;
using DevTasks.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DevTasks.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly DevTasksDbContext _db;

        public DashboardService(DevTasksDbContext db)
        {
            _db = db;
        }

        public async Task<DashboardViewModel> GetDashboardAsync()
        {
            var projects = await _db.Projects
                .AsNoTracking()
                .Include(p => p.Tasks)
                .ToListAsync();

            var tasks = await _db.Tasks
                .AsNoTracking()
                .Include(t => t.Project)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            var pending = tasks.Count(t => t.Status == Models.Enums.TaskStatus.Pending);
            var inProgress = tasks.Count(t => t.Status == Models.Enums.TaskStatus.InProgress);
            var completed = tasks.Count(t => t.Status == Models.Enums.TaskStatus.Completed);

            var recentActivity = tasks
                .Take(6)
                .Select(t => new TaskActivityItem
                {
                    TaskId = t.Id,
                    Title = t.Title,
                    ProjectName = t.Project.Name,
                    StatusLabel = t.Status.GetDisplayName(),
                    StatusBadgeClass = t.Status.GetStatusBadgeClass(),
                    CreatedAt = t.CreatedAt,
                    DueDate = t.DueDate
                })
                .ToList();

            var summaries = projects
                .Select(p => new ProjectSummaryItem
                {
                    ProjectId = p.Id,
                    Name = p.Name,
                    TotalTasks = p.Tasks.Count,
                    CompletedTasks = p.Tasks.Count(t => t.Status == Models.Enums.TaskStatus.Completed),
                    ProgressPercentage = p.Tasks.Count == 0
                        ? 0
                        : (int)Math.Round(p.Tasks.Count(t => t.Status == Models.Enums.TaskStatus.Completed) * 100.0 / p.Tasks.Count)
                })
                .OrderByDescending(p => p.TotalTasks)
                .Take(5)
                .ToList();

            return new DashboardViewModel
            {
                TotalProjects = projects.Count,
                TotalTasks = tasks.Count,
                PendingTasks = pending,
                InProgressTasks = inProgress,
                CompletedTasks = completed,
                CompletionPercentage = tasks.Count == 0 ? 0 : Math.Round(completed * 100.0 / tasks.Count, 1),
                RecentActivity = recentActivity,
                ProjectSummaries = summaries
            };
        }
    }
}

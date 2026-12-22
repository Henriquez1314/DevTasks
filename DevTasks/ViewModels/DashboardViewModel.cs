namespace DevTasks.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalProjects { get; set; }
        public int TotalTasks { get; set; }
        public int PendingTasks { get; set; }
        public int InProgressTasks { get; set; }
        public int CompletedTasks { get; set; }
        public double CompletionPercentage { get; set; }
        public IReadOnlyList<TaskActivityItem> RecentActivity { get; set; } = Array.Empty<TaskActivityItem>();
        public IReadOnlyList<ProjectSummaryItem> ProjectSummaries { get; set; } = Array.Empty<ProjectSummaryItem>();
    }

    public class TaskActivityItem
    {
        public int TaskId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string StatusLabel { get; set; } = string.Empty;
        public string StatusBadgeClass { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class ProjectSummaryItem
    {
        public int ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int ProgressPercentage { get; set; }
    }
}

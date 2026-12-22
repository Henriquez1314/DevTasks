using DevTasks.Models;
using DevTasks.Models.Enums;
using DevTasks.Services;

namespace DevTasks.Tests.Services;

public class DashboardServiceTests
{
    [Fact]
    public async Task GetDashboardAsync_CalculaMetricasYActividadReciente()
    {
        await using var db = TestDbContextFactory.Create();
        var project = new Project { Name = "Proyecto Demo" };
        db.Projects.Add(project);
        await db.SaveChangesAsync();

        var now = DateTime.UtcNow;
        db.Tasks.AddRange(
            new TaskEntity { Title = "T1", Status = TaskStatus.Pending, Priority = TaskPriority.Low, ProjectId = project.Id, CreatedAt = now.AddDays(-4) },
            new TaskEntity { Title = "T2", Status = TaskStatus.InProgress, Priority = TaskPriority.Medium, ProjectId = project.Id, CreatedAt = now.AddDays(-3) },
            new TaskEntity { Title = "T3", Status = TaskStatus.Completed, Priority = TaskPriority.High, ProjectId = project.Id, CreatedAt = now.AddDays(-2) },
            new TaskEntity { Title = "T4", Status = TaskStatus.Completed, Priority = TaskPriority.Medium, ProjectId = project.Id, CreatedAt = now.AddDays(-1) }
        );
        await db.SaveChangesAsync();

        var dashboard = await new DashboardService(db).GetDashboardAsync();

        Assert.Equal(1, dashboard.TotalProjects);
        Assert.Equal(4, dashboard.TotalTasks);
        Assert.Equal(1, dashboard.PendingTasks);
        Assert.Equal(1, dashboard.InProgressTasks);
        Assert.Equal(2, dashboard.CompletedTasks);
        Assert.Equal(50.0, dashboard.CompletionPercentage);
        Assert.Equal(4, dashboard.RecentActivity.Count);
        Assert.Equal("T4", dashboard.RecentActivity[0].Title);
        Assert.Equal("Completada", dashboard.RecentActivity[0].StatusLabel);
        Assert.Single(dashboard.ProjectSummaries);
        Assert.Equal(50, dashboard.ProjectSummaries[0].ProgressPercentage);
    }

    [Fact]
    public async Task GetDashboardAsync_SinTareas_DevuelvePorcentajeCero()
    {
        await using var db = TestDbContextFactory.Create();
        var dashboard = await new DashboardService(db).GetDashboardAsync();

        Assert.Equal(0, dashboard.TotalProjects);
        Assert.Equal(0, dashboard.TotalTasks);
        Assert.Equal(0, dashboard.CompletionPercentage);
        Assert.Empty(dashboard.RecentActivity);
    }
}

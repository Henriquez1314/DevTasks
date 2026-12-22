using DevTasks.ViewModels;

namespace DevTasks.Services
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetDashboardAsync();
    }
}

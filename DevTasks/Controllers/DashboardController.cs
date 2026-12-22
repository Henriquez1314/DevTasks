using DevTasks.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevTasks.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        /// <summary>Panel principal con métricas y actividad reciente desde PostgreSQL.</summary>
        public async Task<IActionResult> Index()
        {
            var model = await _dashboardService.GetDashboardAsync();
            return View(model);
        }
    }
}

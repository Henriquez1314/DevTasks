using DevTasks.Models;
using DevTasks.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevTasks.Controllers
{
    public class ProjectsController : Controller
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        public async Task<IActionResult> Index()
        {
            var projects = await _projectService.GetAllAsync();
            return View(projects);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var project = await _projectService.GetByIdAsync(id.Value, includeTasks: true);
            if (project is null)
            {
                return NotFound();
            }

            return View(project);
        }

        public IActionResult Create()
        {
            return View(new Project());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Project project)
        {
            if (!ModelState.IsValid)
            {
                return View(project);
            }

            try
            {
                await _projectService.CreateAsync(project);
                TempData["Success"] = $"Proyecto '{project.Name}' creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "No se pudo guardar el proyecto. Inténtelo de nuevo.");
                return View(project);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var project = await _projectService.GetByIdAsync(id.Value);
            if (project is null)
            {
                return NotFound();
            }

            return View(project);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Project project)
        {
            if (id != project.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(project);
            }

            if (!await _projectService.ExistsAsync(id))
            {
                return NotFound();
            }

            try
            {
                var updated = await _projectService.UpdateAsync(project);
                if (!updated)
                {
                    return NotFound();
                }

                TempData["Success"] = $"Proyecto '{project.Name}' actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "No se pudo actualizar el proyecto. Inténtelo de nuevo.");
                return View(project);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var project = await _projectService.GetByIdAsync(id.Value, includeTasks: true);
            if (project is null)
            {
                return NotFound();
            }

            return View(project);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _projectService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            TempData["Success"] = "Proyecto eliminado correctamente (incluidas sus tareas).";
            return RedirectToAction(nameof(Index));
        }
    }
}

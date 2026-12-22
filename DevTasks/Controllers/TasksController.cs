using DevTasks.Helpers;
using DevTasks.Models;
using DevTasks.Models.Enums;
using DevTasks.Services;
using DevTasks.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DevTasks.Controllers
{
    public class TasksController : Controller
    {
        private readonly ITaskService _taskService;
        private readonly IProjectService _projectService;

        public TasksController(ITaskService taskService, IProjectService projectService)
        {
            _taskService = taskService;
            _projectService = projectService;
        }

        public async Task<IActionResult> Index(TaskFilterViewModel filter)
        {
            var projects = await _projectService.GetAllAsync();

            var model = new TaskFilterViewModel
            {
                Title = filter.Title,
                Status = filter.Status,
                Priority = filter.Priority,
                ProjectId = filter.ProjectId,
                Projects = projects,
                Tasks = await _taskService.GetAllAsync(filter)
            };
            model.TotalResults = model.Tasks.Count;

            ViewData["Projects"] = new SelectList(projects, "Id", "Name");
            ViewData["Statuses"] = GetEnumSelectList<TaskStatus>();
            ViewData["Priorities"] = GetEnumSelectList<TaskPriority>();

            return View(model);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var task = await _taskService.GetByIdAsync(id.Value);
            if (task is null)
            {
                return NotFound();
            }

            return View(task);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateProjectsAsync();
            return View(new TaskEntity { DueDate = DateTime.Today.AddDays(7) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskEntity task)
        {
            if (task.DueDate.HasValue && task.DueDate.Value.Date < DateTime.UtcNow.Date)
            {
                ModelState.AddModelError(nameof(TaskEntity.DueDate), "La fecha límite no puede ser anterior a hoy.");
            }

            if (!ModelState.IsValid)
            {
                await PopulateProjectsAsync(task.ProjectId);
                return View(task);
            }

            if (!await _taskService.ProjectExistsAsync(task.ProjectId))
            {
                ModelState.AddModelError(nameof(TaskEntity.ProjectId), "El proyecto seleccionado no existe.");
                await PopulateProjectsAsync();
                return View(task);
            }

            try
            {
                await _taskService.CreateAsync(task);
                TempData["Success"] = $"Tarea '{task.Title}' creada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "No se pudo guardar la tarea. Inténtelo de nuevo.");
                await PopulateProjectsAsync(task.ProjectId);
                return View(task);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var task = await _taskService.GetByIdAsync(id.Value);
            if (task is null)
            {
                return NotFound();
            }

            await PopulateProjectsAsync(task.ProjectId);
            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TaskEntity task)
        {
            if (id != task.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await PopulateProjectsAsync(task.ProjectId);
                return View(task);
            }

            if (!await _taskService.ExistsAsync(id))
            {
                return NotFound();
            }

            if (!await _taskService.ProjectExistsAsync(task.ProjectId))
            {
                ModelState.AddModelError(nameof(TaskEntity.ProjectId), "El proyecto seleccionado no existe.");
                await PopulateProjectsAsync();
                return View(task);
            }

            try
            {
                var updated = await _taskService.UpdateAsync(task);
                if (!updated)
                {
                    return NotFound();
                }

                TempData["Success"] = $"Tarea '{task.Title}' actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "No se pudo actualizar la tarea. Inténtelo de nuevo.");
                await PopulateProjectsAsync(task.ProjectId);
                return View(task);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus([FromBody] ChangeStatusRequest request)
        {
            if (request is null || !Enum.IsDefined(typeof(TaskStatus), request.Status))
            {
                return BadRequest(new { success = false, message = "Estado no válido." });
            }

            var updated = await _taskService.UpdateStatusAsync(request.Id, request.Status);
            if (!updated)
            {
                return NotFound(new { success = false, message = "Tarea no encontrada." });
            }

            return Ok(new
            {
                success = true,
                status = (int)request.Status,
                label = request.Status.GetDisplayName(),
                badgeClass = request.Status.GetStatusBadgeClass()
            });
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var task = await _taskService.GetByIdAsync(id.Value);
            if (task is null)
            {
                return NotFound();
            }

            return View(task);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _taskService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            TempData["Success"] = "Tarea eliminada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateProjectsAsync(int? selectedId = null)
        {
            var projects = await _projectService.GetAllAsync();
            ViewData["Projects"] = new SelectList(projects, "Id", "Name", selectedId);
        }

        private static SelectList GetEnumSelectList<TEnum>() where TEnum : struct, Enum
        {
            var items = Enum.GetValues<TEnum>()
                .Select(value => new SelectListItem
                {
                    Value = Convert.ToInt32(value).ToString(),
                    Text = ((Enum)(object)value).GetDisplayName()
                });

            return new SelectList(items, "Value", "Text");
        }
    }

    public sealed record ChangeStatusRequest(int Id, TaskStatus Status);
}

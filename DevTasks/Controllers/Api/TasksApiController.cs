using DevTasks.DTOs;
using DevTasks.Helpers;
using DevTasks.Models.Enums;
using DevTasks.Models.Validation;
using DevTasks.Services;
using DevTasks.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DevTasks.Controllers.Api
{
    /// <summary>API REST para la administración de tareas.</summary>
    [ApiController]
    [Route("api/tasks")]
    [Produces("application/json")]
    public class TasksApiController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly IProjectService _projectService;

        public TasksApiController(ITaskService taskService, IProjectService projectService)
        {
            _taskService = taskService;
            _projectService = projectService;
        }

        /// <summary>Obtiene tareas con filtros opcionales por título, estado, prioridad y proyecto.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TaskDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetTasks(
            [FromQuery] string? title,
            [FromQuery] TaskStatus? status,
            [FromQuery] TaskPriority? priority,
            [FromQuery] int? projectId)
        {
            var filter = new TaskFilterViewModel
            {
                Title = title,
                Status = status,
                Priority = priority,
                ProjectId = projectId
            };

            var tasks = await _taskService.GetAllAsync(filter);
            return Ok(tasks.Select(t => t.ToDto()));
        }

        /// <summary>Obtiene una tarea por su identificador.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TaskDto>> GetTask(int id)
        {
            var task = await _taskService.GetByIdAsync(id);
            if (task is null)
            {
                return NotFound(new { message = $"No se encontró la tarea con id {id}." });
            }

            return Ok(task.ToDto());
        }

        /// <summary>Crea una nueva tarea asociada a un proyecto existente.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(TaskDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TaskDto>> CreateTask([FromBody] CreateTaskDto dto)
        {
            if (dto.DueDate.HasValue && dto.DueDate.Value.Date < DateTime.UtcNow.Date)
            {
                ModelState.AddModelError(nameof(CreateTaskDto.DueDate), "La fecha límite no puede ser anterior a hoy.");
                return ValidationProblem(ModelState);
            }

            if (!await _projectService.ExistsAsync(dto.ProjectId))
            {
                ModelState.AddModelError(nameof(CreateTaskDto.ProjectId), "El proyecto seleccionado no existe.");
                return ValidationProblem(ModelState);
            }

            var task = dto.ToEntity();
            var created = await _taskService.CreateAsync(task);
            var project = await _projectService.GetByIdAsync(created.ProjectId);

            return CreatedAtAction(nameof(GetTask), new { id = created.Id }, created.ToDto(project?.Name));
        }

        /// <summary>Actualiza una tarea existente.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TaskDto>> UpdateTask(int id, [FromBody] UpdateTaskDto dto)
        {
            var existing = await _taskService.GetByIdAsync(id);
            if (existing is null)
            {
                return NotFound(new { message = $"No se encontró la tarea con id {id}." });
            }

            if (!await _projectService.ExistsAsync(dto.ProjectId))
            {
                ModelState.AddModelError(nameof(UpdateTaskDto.ProjectId), "El proyecto seleccionado no existe.");
                return ValidationProblem(ModelState);
            }

            dto.ApplyTo(existing);
            await _taskService.UpdateAsync(existing);
            var project = await _projectService.GetByIdAsync(existing.ProjectId);

            return Ok(existing.ToDto(project?.Name));
        }

        /// <summary>Cambia únicamente el estado de una tarea.</summary>
        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TaskDto>> UpdateTaskStatus(int id, [FromBody] UpdateTaskStatusDto dto)
        {
            if (!Enum.IsDefined(typeof(TaskStatus), dto.Status))
            {
                return BadRequest(new { message = "El estado indicado no es válido." });
            }

            var updated = await _taskService.UpdateStatusAsync(id, dto.Status);
            if (!updated)
            {
                return NotFound(new { message = $"No se encontró la tarea con id {id}." });
            }

            var task = await _taskService.GetByIdAsync(id);
            return Ok(task!.ToDto());
        }

        /// <summary>Elimina una tarea por su identificador.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var deleted = await _taskService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound(new { message = $"No se encontró la tarea con id {id}." });
            }

            return NoContent();
        }
    }

    public sealed class UpdateTaskStatusDto
    {
        [AllowedEnumValue(typeof(TaskStatus), ErrorMessage = "El estado de la tarea no es válido.")]
        public TaskStatus Status { get; set; }
    }
}

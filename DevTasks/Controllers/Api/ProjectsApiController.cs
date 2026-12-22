using DevTasks.DTOs;
using DevTasks.Models;
using DevTasks.Models.Enums;
using DevTasks.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DevTasks.Controllers.Api
{
    /// <summary>API REST para la administración de proyectos.</summary>
    [ApiController]
    [Route("api/projects")]
    [Produces("application/json")]
    public class ProjectsApiController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectsApiController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        /// <summary>Obtiene todos los proyectos.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ProjectDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> GetProjects([FromQuery] ProjectStatus? status)
        {
            var projects = await _projectService.GetAllAsync();
            var result = projects
                .Where(p => !status.HasValue || p.Status == status.Value)
                .Select(p => p.ToDto());

            return Ok(result);
        }

        /// <summary>Obtiene un proyecto por su identificador.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProjectDto>> GetProject(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            if (project is null)
            {
                return NotFound(new { message = $"No se encontró el proyecto con id {id}." });
            }

            return Ok(project.ToDto());
        }

        /// <summary>Crea un nuevo proyecto.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProjectDto>> CreateProject([FromBody] CreateProjectDto dto)
        {
            var project = dto.ToEntity();
            var created = await _projectService.CreateAsync(project);

            return CreatedAtAction(nameof(GetProject), new { id = created.Id }, created.ToDto());
        }

        /// <summary>Actualiza un proyecto existente.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProjectDto>> UpdateProject(int id, [FromBody] UpdateProjectDto dto)
        {
            var existing = await _projectService.GetByIdAsync(id);
            if (existing is null)
            {
                return NotFound(new { message = $"No se encontró el proyecto con id {id}." });
            }

            dto.ApplyTo(existing);
            await _projectService.UpdateAsync(existing);

            return Ok(existing.ToDto());
        }

        /// <summary>Elimina un proyecto y sus tareas asociadas.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var deleted = await _projectService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound(new { message = $"No se encontró el proyecto con id {id}." });
            }

            return NoContent();
        }
    }
}

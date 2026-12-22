using System.ComponentModel.DataAnnotations;
using DevTasks.Models.Enums;
using DevTasks.Models.Validation;

namespace DevTasks.DTOs
{
    public class ProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public ProjectStatus Status { get; set; }
        public string StatusLabel { get; set; } = string.Empty;
        public int TaskCount { get; set; }
    }

    public class CreateProjectDto
    {
        [Required(ErrorMessage = "El nombre del proyecto es obligatorio.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        public string? Description { get; set; }

        [AllowedEnumValue(typeof(ProjectStatus), ErrorMessage = "El estado del proyecto no es válido.")]
        public ProjectStatus Status { get; set; } = ProjectStatus.Active;
    }

    public class UpdateProjectDto : CreateProjectDto
    {
    }
}

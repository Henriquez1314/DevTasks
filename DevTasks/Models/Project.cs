using System.ComponentModel.DataAnnotations;
using DevTasks.Models.Enums;
using DevTasks.Models.Validation;

namespace DevTasks.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del proyecto es obligatorio.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [AllowedEnumValue(typeof(ProjectStatus), ErrorMessage = "El estado del proyecto no es válido.")]
        public ProjectStatus Status { get; set; } = ProjectStatus.Active;

        public ICollection<TaskEntity> Tasks { get; set; } = new List<TaskEntity>();
    }
}

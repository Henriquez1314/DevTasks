using System.ComponentModel.DataAnnotations;
using DevTasks.Models.Enums;
using DevTasks.Models.Validation;

namespace DevTasks.Models
{
    /// <summary>
    /// Entidad de dominio que representa una tarea asociada a un proyecto.
    /// Se mapea con el alias global TaskEntity para no colisionar con System.Threading.Tasks.Task.
    /// </summary>
    public class Task
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título de la tarea es obligatorio.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "El título debe tener entre 2 y 150 caracteres.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "La descripción no puede superar los 1000 caracteres.")]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.Date)]
        [Range(typeof(DateTime), "2000-01-01", "2100-12-31", ErrorMessage = "La fecha límite debe estar entre el 01/01/2000 y el 31/12/2100.")]
        [Display(Name = "Fecha límite")]
        public DateTime? DueDate { get; set; }

        [AllowedEnumValue(typeof(TaskStatus), ErrorMessage = "El estado de la tarea no es válido.")]
        public TaskStatus Status { get; set; } = TaskStatus.Pending;

        [AllowedEnumValue(typeof(TaskPriority), ErrorMessage = "La prioridad de la tarea no es válida.")]
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        [Required(ErrorMessage = "Debe seleccionar un proyecto.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un proyecto válido.")]
        [Display(Name = "Proyecto")]
        public int ProjectId { get; set; }

        public Project Project { get; set; } = null!;
    }
}

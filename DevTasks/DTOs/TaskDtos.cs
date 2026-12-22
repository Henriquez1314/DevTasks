using System.ComponentModel.DataAnnotations;
using DevTasks.Models.Enums;
using DevTasks.Models.Validation;

namespace DevTasks.DTOs
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public TaskStatus Status { get; set; }
        public string StatusLabel { get; set; } = string.Empty;
        public TaskPriority Priority { get; set; }
        public string PriorityLabel { get; set; } = string.Empty;
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
    }

    public class CreateTaskDto
    {
        [Required(ErrorMessage = "El título de la tarea es obligatorio.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "El título debe tener entre 2 y 150 caracteres.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "La descripción no puede superar los 1000 caracteres.")]
        public string? Description { get; set; }

        [DataType(DataType.Date)]
        [Range(typeof(DateTime), "2000-01-01", "2100-12-31", ErrorMessage = "La fecha límite debe estar entre el 01/01/2000 y el 31/12/2100.")]
        public DateTime? DueDate { get; set; }

        [AllowedEnumValue(typeof(TaskStatus), ErrorMessage = "El estado de la tarea no es válido.")]
        public TaskStatus Status { get; set; } = TaskStatus.Pending;

        [AllowedEnumValue(typeof(TaskPriority), ErrorMessage = "La prioridad de la tarea no es válida.")]
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        [Required(ErrorMessage = "Debe seleccionar un proyecto.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un proyecto válido.")]
        public int ProjectId { get; set; }
    }

    public class UpdateTaskDto : CreateTaskDto
    {
    }
}

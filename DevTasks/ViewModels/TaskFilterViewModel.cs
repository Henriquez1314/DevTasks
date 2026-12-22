using System.ComponentModel.DataAnnotations;
using DevTasks.Models;
using DevTasks.Models.Enums;

namespace DevTasks.ViewModels
{
    public class TaskFilterViewModel
    {
        [Display(Name = "Buscar por título")]
        public string? Title { get; set; }

        [Display(Name = "Estado")]
        public TaskStatus? Status { get; set; }

        [Display(Name = "Prioridad")]
        public TaskPriority? Priority { get; set; }

        [Display(Name = "Proyecto")]
        public int? ProjectId { get; set; }

        public IReadOnlyList<TaskEntity> Tasks { get; set; } = Array.Empty<TaskEntity>();
        public IReadOnlyList<Project> Projects { get; set; } = Array.Empty<Project>();
        public int TotalResults { get; set; }
    }
}

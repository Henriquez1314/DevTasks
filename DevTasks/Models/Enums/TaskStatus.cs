using System.ComponentModel.DataAnnotations;

namespace DevTasks.Models.Enums
{
    public enum TaskStatus
    {
        [Display(Name = "Pendiente")]
        Pending = 0,

        [Display(Name = "En progreso")]
        InProgress = 1,

        [Display(Name = "Completada")]
        Completed = 2
    }
}

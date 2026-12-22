using System.ComponentModel.DataAnnotations;

namespace DevTasks.Models.Enums
{
    public enum TaskPriority
    {
        [Display(Name = "Baja")]
        Low = 0,

        [Display(Name = "Media")]
        Medium = 1,

        [Display(Name = "Alta")]
        High = 2
    }
}

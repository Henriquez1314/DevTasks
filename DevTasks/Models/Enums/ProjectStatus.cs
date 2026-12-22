using System.ComponentModel.DataAnnotations;

namespace DevTasks.Models.Enums
{
    public enum ProjectStatus
    {
        [Display(Name = "Activo")]
        Active = 0,

        [Display(Name = "En pausa")]
        OnHold = 1,

        [Display(Name = "Finalizado")]
        Completed = 2
    }
}

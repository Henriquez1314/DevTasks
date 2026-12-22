using System.ComponentModel.DataAnnotations;
using System.Reflection;
using DevTasks.Models.Enums;

namespace DevTasks.Helpers
{
    public static class EnumExtensions
    {
        public static string GetDisplayName(this Enum value)
        {
            var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
            var attribute = member?.GetCustomAttribute<DisplayAttribute>();
            return attribute?.Name ?? value.ToString();
        }

        public static string GetStatusBadgeClass(this TaskStatus status) => status switch
        {
            TaskStatus.Pending => "badge badge-pending",
            TaskStatus.InProgress => "badge badge-progress",
            TaskStatus.Completed => "badge badge-completed",
            _ => "badge"
        };

        public static string GetPriorityBadgeClass(this TaskPriority priority) => priority switch
        {
            TaskPriority.Low => "badge badge-priority-low",
            TaskPriority.Medium => "badge badge-priority-medium",
            TaskPriority.High => "badge badge-priority-high",
            _ => "badge"
        };

        public static string GetProjectStatusBadgeClass(this ProjectStatus status) => status switch
        {
            ProjectStatus.Active => "badge badge-completed",
            ProjectStatus.OnHold => "badge badge-progress",
            ProjectStatus.Completed => "badge badge-pending",
            _ => "badge"
        };
    }
}

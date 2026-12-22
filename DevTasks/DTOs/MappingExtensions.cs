using DevTasks.Helpers;
using DevTasks.Models;
using DevTasks.Models.Enums;

namespace DevTasks.DTOs
{
    /// <summary>
    /// Mapeo explícito entre entidades EF y DTOs para no exponer las entidades en la API.
    /// </summary>
    public static class MappingExtensions
    {
        public static ProjectDto ToDto(this Project project, int? taskCount = null) => new()
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt,
            Status = project.Status,
            StatusLabel = project.Status.GetDisplayName(),
            TaskCount = taskCount ?? project.Tasks.Count
        };

        public static Project ToEntity(this CreateProjectDto dto) => new()
        {
            Name = dto.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            Status = dto.Status
        };

        public static void ApplyTo(this UpdateProjectDto dto, Project entity)
        {
            entity.Name = dto.Name.Trim();
            entity.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
            entity.Status = dto.Status;
        }

        public static TaskDto ToDto(this TaskEntity task, string? projectName = null) => new()
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            CreatedAt = task.CreatedAt,
            DueDate = task.DueDate,
            Status = task.Status,
            StatusLabel = task.Status.GetDisplayName(),
            Priority = task.Priority,
            PriorityLabel = task.Priority.GetDisplayName(),
            ProjectId = task.ProjectId,
            ProjectName = projectName ?? task.Project?.Name ?? string.Empty
        };

        public static TaskEntity ToEntity(this CreateTaskDto dto) => new()
        {
            Title = dto.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            DueDate = dto.DueDate?.Date,
            Status = dto.Status,
            Priority = dto.Priority,
            ProjectId = dto.ProjectId
        };

        public static void ApplyTo(this UpdateTaskDto dto, TaskEntity entity)
        {
            entity.Title = dto.Title.Trim();
            entity.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
            entity.DueDate = dto.DueDate?.Date;
            entity.Status = dto.Status;
            entity.Priority = dto.Priority;
            entity.ProjectId = dto.ProjectId;
        }
    }
}

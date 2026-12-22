using System.ComponentModel.DataAnnotations;
using DevTasks.DTOs;
using DevTasks.Models.Enums;
using DevTasks.Models.Validation;

namespace DevTasks.Tests;

public class ValidationTests
{
    [Theory]
    [InlineData(TaskStatus.Pending, true)]
    [InlineData(TaskStatus.InProgress, true)]
    [InlineData(TaskStatus.Completed, true)]
    [InlineData((TaskStatus)99, false)]
    public void AllowedEnumValueAttribute_ValidaValoresPermitidos(TaskStatus value, bool expectedValid)
    {
        var attribute = new AllowedEnumValueAttribute(typeof(TaskStatus));
        var result = attribute.GetValidationResult(value, new ValidationContext(new object()));
        Assert.Equal(expectedValid, result is null);
    }

    [Fact]
    public void CreateTaskDto_CamposObligatoriosYLongitudes()
    {
        var invalid = new CreateTaskDto { Title = "A", ProjectId = 0 };
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(invalid, new ValidationContext(invalid), results, validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateTaskDto.Title)));
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateTaskDto.ProjectId)));

        var valid = new CreateTaskDto
        {
            Title = "Tarea válida",
            ProjectId = 1,
            Status = TaskStatus.Pending,
            Priority = TaskPriority.Medium,
            DueDate = DateTime.UtcNow.AddDays(3).Date
        };
        results.Clear();

        Assert.True(Validator.TryValidateObject(valid, new ValidationContext(valid), results, validateAllProperties: true));
    }

    [Fact]
    public void CreateProjectDto_ValidaNombreYEstado()
    {
        var invalid = new CreateProjectDto { Name = "", Status = (ProjectStatus)77 };
        var results = new List<ValidationResult>();

        Assert.False(Validator.TryValidateObject(invalid, new ValidationContext(invalid), results, validateAllProperties: true));
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateProjectDto.Name)));
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateProjectDto.Status)));
    }
}

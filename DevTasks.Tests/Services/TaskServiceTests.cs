using DevTasks.Models;
using DevTasks.Models.Enums;
using DevTasks.Services;
using DevTasks.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DevTasks.Tests.Services;

public class TaskServiceTests
{
    [Fact]
    public async Task CreateAsync_ConProyectoInexistente_LanzaInvalidOperationException()
    {
        await using var db = TestDbContextFactory.Create();
        var service = new TaskService(db);

        var task = new TaskEntity { Title = "Tarea sin proyecto", ProjectId = 999 };

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(task));
    }

    [Fact]
    public async Task CreateAsync_ConProyectoValido_PersisteLaTarea()
    {
        await using var db = TestDbContextFactory.Create();
        var project = new Project { Name = "Proyecto A" };
        db.Projects.Add(project);
        await db.SaveChangesAsync();

        var service = new TaskService(db);
        var created = await service.CreateAsync(new TaskEntity
        {
            Title = "Revisar diseño",
            Description = "Validar contraste",
            Priority = TaskPriority.High,
            Status = TaskStatus.Pending,
            ProjectId = project.Id
        });

        Assert.True(created.Id > 0);
        Assert.Equal(DateTime.UtcNow.Date, created.CreatedAt.Date);

        var stored = await service.GetByIdAsync(created.Id);
        Assert.NotNull(stored);
        Assert.Equal("Revisar diseño", stored.Title);
        Assert.Equal(TaskPriority.High, stored.Priority);
    }

    [Fact]
    public async Task GetAllAsync_FiltraPorTituloEstadoPrioridadYProyecto()
    {
        await using var db = TestDbContextFactory.Create();
        var p1 = new Project { Name = "Web" };
        var p2 = new Project { Name = "API" };
        db.Projects.AddRange(p1, p2);
        db.Tasks.AddRange(
            new TaskEntity { Title = "Diseñar cabecera", Status = TaskStatus.Pending, Priority = TaskPriority.High, ProjectId = p1.Id },
            new TaskEntity { Title = "Documentar API", Status = TaskStatus.InProgress, Priority = TaskPriority.High, ProjectId = p2.Id },
            new TaskEntity { Title = "Documentar filtros", Status = TaskStatus.Completed, Priority = TaskPriority.Low, ProjectId = p2.Id }
        );
        await db.SaveChangesAsync();

        var service = new TaskService(db);

        var byTitle = await service.GetAllAsync(new TaskFilterViewModel { Title = "DOCUMENTAR" });
        Assert.Equal(2, byTitle.Count);

        var byStatus = await service.GetAllAsync(new TaskFilterViewModel { Status = TaskStatus.InProgress });
        Assert.Single(byStatus);
        Assert.Equal("Documentar API", byStatus[0].Title);

        var byPriority = await service.GetAllAsync(new TaskFilterViewModel { Priority = TaskPriority.High });
        Assert.Equal(2, byPriority.Count);

        var byProject = await service.GetAllAsync(new TaskFilterViewModel { ProjectId = p2.Id });
        Assert.Equal(2, byProject.Count);

        var combined = await service.GetAllAsync(new TaskFilterViewModel
        {
            Title = "documentar",
            Status = TaskStatus.Completed,
            Priority = TaskPriority.Low,
            ProjectId = p2.Id
        });
        Assert.Single(combined);
        Assert.Equal("Documentar filtros", combined[0].Title);
    }

    [Fact]
    public async Task UpdateStatusAsync_ActualizaEstadoYOdevuelveFalseSiNoExiste()
    {
        await using var db = TestDbContextFactory.Create();
        var project = new Project { Name = "Proyecto" };
        db.Projects.Add(project);
        var task = new TaskEntity { Title = "Tarea", ProjectId = 0 };
        task.Project = project;
        db.Tasks.Add(task);
        await db.SaveChangesAsync();

        var service = new TaskService(db);

        Assert.False(await service.UpdateStatusAsync(9999, TaskStatus.Completed));
        Assert.True(await service.UpdateStatusAsync(task.Id, TaskStatus.Completed));

        var updated = await db.Tasks.AsNoTracking().FirstAsync(t => t.Id == task.Id);
        Assert.Equal(TaskStatus.Completed, updated.Status);
    }

    [Fact]
    public async Task UpdateAsync_ConProyectoInexistente_LanzaInvalidOperationException()
    {
        await using var db = TestDbContextFactory.Create();
        var project = new Project { Name = "Proyecto" };
        db.Projects.Add(project);
        var task = new TaskEntity { Title = "Original", ProjectId = 0 };
        task.Project = project;
        db.Tasks.Add(task);
        await db.SaveChangesAsync();

        var service = new TaskService(db);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateAsync(new TaskEntity
        {
            Id = task.Id,
            Title = "Modificada",
            ProjectId = 12345
        }));
    }

    [Fact]
    public async Task DeleteAsync_EliminaTareaYOdevuelveFalseSiNoExiste()
    {
        await using var db = TestDbContextFactory.Create();
        var project = new Project { Name = "Proyecto" };
        db.Projects.Add(project);
        var task = new TaskEntity { Title = "Eliminable", ProjectId = 0 };
        task.Project = project;
        db.Tasks.Add(task);
        await db.SaveChangesAsync();

        var service = new TaskService(db);

        Assert.False(await service.DeleteAsync(9999));
        Assert.True(await service.DeleteAsync(task.Id));
        Assert.False(await service.ExistsAsync(task.Id));
    }
}

using DevTasks.Models;
using DevTasks.Models.Enums;
using DevTasks.Services;

namespace DevTasks.Tests.Services;

public class ProjectServiceTests
{
    [Fact]
    public async Task CrudCompletoDeProyectos()
    {
        await using var db = TestDbContextFactory.Create();
        var service = new ProjectService(db);

        var created = await service.CreateAsync(new Project
        {
            Name = "Portal de clientes",
            Description = "Descripción inicial",
            Status = ProjectStatus.Active
        });

        Assert.True(created.Id > 0);
        Assert.True(await service.ExistsAsync(created.Id));

        var fetched = await service.GetByIdAsync(created.Id, includeTasks: true);
        Assert.NotNull(fetched);
        Assert.Equal("Portal de clientes", fetched.Name);

        fetched.Name = "Portal actualizado";
        fetched.Status = ProjectStatus.OnHold;
        Assert.True(await service.UpdateAsync(fetched));
        Assert.False(await service.UpdateAsync(new Project { Id = 9999, Name = "Inexistente" }));

        var updated = await service.GetByIdAsync(created.Id);
        Assert.Equal("Portal actualizado", updated!.Name);
        Assert.Equal(ProjectStatus.OnHold, updated.Status);

        var all = await service.GetAllAsync();
        Assert.Single(all);

        Assert.True(await service.DeleteAsync(created.Id));
        Assert.False(await service.DeleteAsync(created.Id));
        Assert.Empty(await service.GetAllAsync());
    }
}

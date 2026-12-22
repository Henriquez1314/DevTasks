using DevTasks.Data;
using Microsoft.EntityFrameworkCore;

namespace DevTasks.Tests;

internal static class TestDbContextFactory
{
    public static DevTasksDbContext Create()
    {
        var options = new DbContextOptionsBuilder<DevTasksDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new DevTasksDbContext(options);
    }
}

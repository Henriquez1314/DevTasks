using DevTasks.Data;
using DevTasks.Models.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DevTasks.Tests;

/// <summary>
/// Arranca el pipeline real de ASP.NET Core sustituyendo únicamente el proveedor de EF Core
/// por InMemory para pruebas automatizadas. La aplicación en ejecución usa PostgreSQL.
/// </summary>
public sealed class DevTasksTestFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            var databaseName = "DevTasksTests_" + Guid.NewGuid();
            services.RemoveAll<DbContextOptions<DevTasksDbContext>>();
            services.RemoveAll<Microsoft.EntityFrameworkCore.Infrastructure.IDbContextOptionsConfiguration<DevTasksDbContext>>();

            // Elimina los servicios internos registrados por UseNpgsql para no mezclar proveedores.
            var npgsqlDescriptors = services
                .Where(d =>
                    (d.ServiceType.Assembly.GetName().Name?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (d.ImplementationType?.Assembly.GetName().Name?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) ?? false))
                .ToList();
            foreach (var descriptor in npgsqlDescriptors)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<DevTasksDbContext>(options =>
                options.UseInMemoryDatabase(databaseName));

            // Semilla mínima y determinista para las pruebas HTTP.
            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DevTasksDbContext>();
            var project = new DevTasks.Models.Project
            {
                Id = 1,
                Name = "Proyecto de prueba",
                Description = "Descripción de prueba",
                Status = DevTasks.Models.Enums.ProjectStatus.Active
            };
            db.Projects.Add(project);
            db.Tasks.Add(new TaskEntity
            {
                Id = 1,
                Title = "Tarea de prueba",
                Description = "Detalle de prueba",
                Status = TaskStatus.Pending,
                Priority = TaskPriority.High,
                ProjectId = 1
            });
            db.SaveChanges();
        });
    }
}

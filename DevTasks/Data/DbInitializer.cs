using DevTasks.Models;
using DevTasks.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace DevTasks.Data
{
    /// <summary>
    /// Aplica migraciones y carga datos iniciales de demostración si la base de datos está vacía.
    /// </summary>
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DevTasksDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DevTasks.Database");

            // En PostgreSQL se aplican migraciones; con proveedores no relacionales
            // (utilizados exclusivamente en pruebas) se omite este paso.
            if (db.Database.IsRelational())
            {
                await db.Database.MigrateAsync();
            }

            if (await db.Projects.AnyAsync())
            {
                return;
            }

            var now = DateTime.UtcNow;

            var web = new Project
            {
                Name = "Rediseño del sitio web",
                Description = "Renovación de la identidad visual y experiencia de usuario del sitio corporativo.",
                CreatedAt = now.AddDays(-18),
                Status = ProjectStatus.Active
            };

            var api = new Project
            {
                Name = "API de gestión interna",
                Description = "Servicios REST para la integración de herramientas internas.",
                CreatedAt = now.AddDays(-12),
                Status = ProjectStatus.Active
            };

            var mobile = new Project
            {
                Name = "App móvil de reportes",
                Description = "Prototipo de aplicación para consultar indicadores en dispositivos móviles.",
                CreatedAt = now.AddDays(-30),
                Status = ProjectStatus.OnHold
            };

            db.Projects.AddRange(web, api, mobile);
            await db.SaveChangesAsync();

            db.Tasks.AddRange(
                new TaskEntity
                {
                    Title = "Definir paleta de colores y tipografía",
                    Description = "Seleccionar los tokens visuales del nuevo sistema de diseño.",
                    CreatedAt = now.AddDays(-17),
                    DueDate = now.AddDays(-10),
                    Status = TaskStatus.Completed,
                    Priority = TaskPriority.Medium,
                    ProjectId = web.Id
                },
                new TaskEntity
                {
                    Title = "Maquetar la página de inicio",
                    Description = "Implementar el hero, navegación y secciones principales en Razor.",
                    CreatedAt = now.AddDays(-15),
                    DueDate = now.AddDays(3),
                    Status = TaskStatus.InProgress,
                    Priority = TaskPriority.High,
                    ProjectId = web.Id
                },
                new TaskEntity
                {
                    Title = "Optimizar imágenes para responsive",
                    Description = "Generar versiones optimizadas y verificar carga en móvil.",
                    CreatedAt = now.AddDays(-9),
                    DueDate = now.AddDays(8),
                    Status = TaskStatus.Pending,
                    Priority = TaskPriority.Low,
                    ProjectId = web.Id
                },
                new TaskEntity
                {
                    Title = "Documentar endpoints con Swagger",
                    Description = "Añadir descripciones, ejemplos y códigos de respuesta en OpenAPI.",
                    CreatedAt = now.AddDays(-11),
                    DueDate = now.AddDays(2),
                    Status = TaskStatus.InProgress,
                    Priority = TaskPriority.High,
                    ProjectId = api.Id
                },
                new TaskEntity
                {
                    Title = "Validar DTOs de creación y edición",
                    Description = "Comprobar campos obligatorios, longitudes y enums permitidos.",
                    CreatedAt = now.AddDays(-10),
                    DueDate = now.AddDays(-2),
                    Status = TaskStatus.Completed,
                    Priority = TaskPriority.Medium,
                    ProjectId = api.Id
                },
                new TaskEntity
                {
                    Title = "Configurar manejo de errores 404 y 400",
                    Description = "Estandarizar respuestas HTTP de la API REST.",
                    CreatedAt = now.AddDays(-6),
                    DueDate = now.AddDays(5),
                    Status = TaskStatus.Pending,
                    Priority = TaskPriority.High,
                    ProjectId = api.Id
                },
                new TaskEntity
                {
                    Title = "Diseñar pantalla de resumen de indicadores",
                    Description = "Borrador de tarjetas y gráficos para el dashboard móvil.",
                    CreatedAt = now.AddDays(-28),
                    DueDate = now.AddDays(-14),
                    Status = TaskStatus.Completed,
                    Priority = TaskPriority.Low,
                    ProjectId = mobile.Id
                },
                new TaskEntity
                {
                    Title = "Investigar navegación por pestañas",
                    Description = "Evaluar alternativas nativas antes de reanudar el proyecto.",
                    CreatedAt = now.AddDays(-20),
                    DueDate = null,
                    Status = TaskStatus.Pending,
                    Priority = TaskPriority.Medium,
                    ProjectId = mobile.Id
                }
            );

            await db.SaveChangesAsync();
            logger.LogInformation("Datos iniciales de DevTasks cargados correctamente.");
        }
    }
}

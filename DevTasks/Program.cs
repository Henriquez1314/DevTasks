using System.Reflection;
using System.Text.Json.Serialization;
using DevTasks.Data;
using DevTasks.Services;
using Microsoft.EntityFrameworkCore;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Base de datos PostgreSQL (la cadena puede overridearse con ConnectionStrings__DefaultConnection
// o con dotnet user-secrets).
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión 'ConnectionStrings:DefaultConnection'. " +
        "Configúrala en appsettings.Development.json, User Secrets o la variable de entorno ConnectionStrings__DefaultConnection.");

builder.Services.AddDbContext<DevTasksDbContext>(options =>
    options.UseNpgsql(connectionString));

// Servicios de lógica de negocio.
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// MVC + API REST.
builder.Services.AddControllersWithViews(options =>
    {
        // Las propiedades obligatorias se declaran explícitamente con [Required];
        // evita que las propiedades de navegación de EF se marquen como requeridas por defecto.
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    })
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();

// Swagger / OpenAPI.
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "DevTasks API",
        Version = "v1",
        Description = "API REST para administrar proyectos y tareas de DevTasks.",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "DevTasks"
        }
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Aplica migraciones y carga datos de demostración si la BD está vacía.
// Si PostgreSQL no está disponible, la aplicación falla con un error explícito en lugar de simular datos.
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        await DbInitializer.InitializeAsync(app.Services);
    }
    catch (Exception ex)
    {
        logger.LogCritical(ex,
            "No se pudo conectar o inicializar PostgreSQL. Verifique el servicio de PostgreSQL y la cadena ConnectionStrings:DefaultConnection.");
        throw;
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "DevTasks API v1");
    options.DocumentTitle = "DevTasks API - Documentación";
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

// Manejo de errores de PostgreSQL en la API: respuesta JSON clara sin exponer credenciales.
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex) when (ex is NpgsqlException || ex is DbUpdateException || ex.InnerException is NpgsqlException)
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Error de base de datos al procesar {Method} {Path}", context.Request.Method, context.Request.Path);

        if (context.Request.Path.StartsWithSegments("/api") && !context.Response.HasStarted)
        {
            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            await context.Response.WriteAsJsonAsync(new
            {
                message = "No se pudo completar la operación contra PostgreSQL. Compruebe la conexión e inténtelo de nuevo."
            });
            return;
        }

        throw;
    }
});

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// Expone Program para las pruebas de integración con WebApplicationFactory.
public partial class Program { }


using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DevTasks.Tests.Integration;

public sealed class HttpPipelineTests : IDisposable
{
    private readonly DevTasksTestFactory _factory;
    private readonly HttpClient _client;

    public HttpPipelineTests()
    {
        _factory = new DevTasksTestFactory();
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task Get_Raiz_RedirigeAlDashboardConDatos()
    {
        var response = await _client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("Resumen de tu espacio de trabajo", html);
        Assert.Contains("Total de proyectos", html);
        Assert.Contains("Tarea de prueba", html);
    }

    [Fact]
    public async Task Get_Tareas_AplicaFiltrosReales()
    {
        var withMatch = await _client.GetAsync("/Tasks?Title=prueba&Status=Pending&Priority=High&ProjectId=1");
        var htmlMatch = await withMatch.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, withMatch.StatusCode);
        Assert.Contains("Tarea de prueba", htmlMatch);

        var withoutMatch = await _client.GetAsync("/Tasks?Status=Completed");
        var htmlNoMatch = await withoutMatch.Content.ReadAsStringAsync();
        Assert.Contains("No se encontraron tareas", htmlNoMatch);
    }

    [Fact]
    public async Task Get_Proyectos_ListaYDetalle()
    {
        var list = await _client.GetAsync("/Projects");
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Contains("Proyecto de prueba", await list.Content.ReadAsStringAsync());

        var details = await _client.GetAsync("/Projects/Details/1");
        Assert.Equal(HttpStatusCode.OK, details.StatusCode);
        Assert.Contains("Información general", await details.Content.ReadAsStringAsync());

        var missing = await _client.GetAsync("/Projects/Details/9999");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Get_Swagger_DocumentaEndpointsDeLaApi()
    {
        var response = await _client.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("\"/api/tasks\"", json);
        Assert.Contains("\"/api/projects\"", json);
        Assert.Contains("\"/api/tasks/{id}\"", json);
    }

    [Fact]
    public async Task ApiTasks_CrudCompletoFiltrosYValidaciones()
    {
        // Crear
        var create = await _client.PostAsJsonAsync("/api/tasks", new
        {
            title = "Nueva tarea API",
            description = "Creada desde la API",
            status = "Pending",
            priority = "Medium",
            projectId = 1,
            dueDate = DateTime.UtcNow.AddDays(5).Date
        });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var created = await create.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetInt32();
        Assert.Equal("Nueva tarea API", created.GetProperty("title").GetString());
        Assert.Equal("Proyecto de prueba", created.GetProperty("projectName").GetString());
        Assert.Equal("Pendiente", created.GetProperty("statusLabel").GetString());

        // Consultar
        var get = await _client.GetAsync($"/api/tasks/{id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        // Listar con filtros
        var filtered = await _client.GetFromJsonAsync<JsonElement>("/api/tasks?title=Nueva&status=Pending&priority=Medium&projectId=1");
        Assert.Equal(1, filtered.GetArrayLength());

        // Actualizar
        var update = await _client.PutAsJsonAsync($"/api/tasks/{id}", new
        {
            title = "Tarea actualizada",
            description = "Editada",
            status = "InProgress",
            priority = "High",
            projectId = 1,
            dueDate = DateTime.UtcNow.AddDays(10).Date
        });
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var updated = await update.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Tarea actualizada", updated.GetProperty("title").GetString());
        Assert.Equal("En progreso", updated.GetProperty("statusLabel").GetString());

        // Cambiar estado
        var patch = await _client.PatchAsJsonAsync($"/api/tasks/{id}/status", new { status = "Completed" });
        Assert.Equal(HttpStatusCode.OK, patch.StatusCode);
        var patched = await patch.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Completada", patched.GetProperty("statusLabel").GetString());

        // Eliminar
        var delete = await _client.DeleteAsync($"/api/tasks/{id}");
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/tasks/{id}")).StatusCode);

        // Validaciones: título corto, enum inválido, proyecto inexistente, fecha pasada
        var invalidTitle = await _client.PostAsJsonAsync("/api/tasks", new
        {
            title = "A",
            status = "Pending",
            priority = "Low",
            projectId = 1
        });
        Assert.Equal(HttpStatusCode.BadRequest, invalidTitle.StatusCode);

        var invalidEnum = await _client.PostAsJsonAsync("/api/tasks", new
        {
            title = "Tarea con estado inválido",
            status = "NoExiste",
            priority = "Low",
            projectId = 1
        });
        Assert.Equal(HttpStatusCode.BadRequest, invalidEnum.StatusCode);

        var invalidProject = await _client.PostAsJsonAsync("/api/tasks", new
        {
            title = "Tarea sin proyecto",
            status = "Pending",
            priority = "Low",
            projectId = 9999
        });
        Assert.Equal(HttpStatusCode.BadRequest, invalidProject.StatusCode);

        var pastDueDate = await _client.PostAsJsonAsync("/api/tasks", new
        {
            title = "Tarea con fecha pasada",
            status = "Pending",
            priority = "Low",
            projectId = 1,
            dueDate = DateTime.UtcNow.AddDays(-2).Date
        });
        Assert.Equal(HttpStatusCode.BadRequest, pastDueDate.StatusCode);

        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/api/tasks/9999")).StatusCode);
    }

    [Fact]
    public async Task ApiProjects_CrudCompletoYValidaciones()
    {
        var create = await _client.PostAsJsonAsync("/api/projects", new
        {
            name = "Proyecto API",
            description = "Creado desde Swagger",
            status = "Active"
        });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var created = await create.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetInt32();

        var get = await _client.GetAsync($"/api/projects/{id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        var update = await _client.PutAsJsonAsync($"/api/projects/{id}", new
        {
            name = "Proyecto API editado",
            description = "Actualizado",
            status = "OnHold"
        });
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var updated = await update.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Proyecto API editado", updated.GetProperty("name").GetString());
        Assert.Equal("En pausa", updated.GetProperty("statusLabel").GetString());

        var invalid = await _client.PostAsJsonAsync("/api/projects", new { name = "", status = "Wrong" });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);

        var delete = await _client.DeleteAsync($"/api/projects/{id}");
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/projects/{id}")).StatusCode);
    }

    [Fact]
    public async Task MvcForms_CrearProyectoYTareaConAntiforgeryYValidacionServidor()
    {
        var projectToken = await GetAntiforgeryTokenAsync("/Projects/Create");
        var createProject = await _client.PostAsync("/Projects/Create", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Name"] = "Proyecto MVC",
            ["Description"] = "Creado mediante formulario",
            ["Status"] = "Active",
            ["__RequestVerificationToken"] = projectToken
        }));
        Assert.Equal(HttpStatusCode.OK, createProject.StatusCode); // sigue la redirección a /Projects
        var projectHtml = WebUtility.HtmlDecode(await createProject.Content.ReadAsStringAsync());
        Assert.Contains("Proyecto 'Proyecto MVC' creado correctamente.", projectHtml);
        Assert.Contains("Proyecto MVC", projectHtml);

        var taskToken = await GetAntiforgeryTokenAsync("/Tasks/Create");
        var createTask = await _client.PostAsync("/Tasks/Create", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Title"] = "Tarea MVC",
            ["Description"] = "Creada desde Razor",
            ["ProjectId"] = "1",
            ["Status"] = "0",
            ["Priority"] = "1",
            ["DueDate"] = DateTime.UtcNow.AddDays(4).ToString("yyyy-MM-dd"),
            ["__RequestVerificationToken"] = taskToken
        }));
        Assert.Equal(HttpStatusCode.OK, createTask.StatusCode);
        var taskHtml = WebUtility.HtmlDecode(await createTask.Content.ReadAsStringAsync());

        Assert.Contains("Tarea 'Tarea MVC' creada correctamente.", taskHtml);
        Assert.Contains("Tarea MVC", taskHtml);
        Assert.DoesNotContain("validation-summary-errors", taskHtml);

        var invalidToken = await GetAntiforgeryTokenAsync("/Tasks/Create");
        var invalidTask = await _client.PostAsync("/Tasks/Create", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Title"] = "A",
            ["ProjectId"] = "0",
            ["Status"] = "0",
            ["Priority"] = "1",
            ["__RequestVerificationToken"] = invalidToken
        }));
        Assert.Equal(HttpStatusCode.OK, invalidTask.StatusCode);
        var invalidHtml = WebUtility.HtmlDecode(await invalidTask.Content.ReadAsStringAsync());
        Assert.Contains("El título debe tener entre 2 y 150 caracteres.", invalidHtml);
        Assert.Contains("Debe seleccionar un proyecto válido.", invalidHtml);
    }

    [Fact]
    public async Task Tasks_ChangeStatus_ActualizaEstadoPorAjaxConAntiforgery()
    {
        var token = await GetAntiforgeryTokenAsync("/Tasks");

        using var request = new HttpRequestMessage(HttpMethod.Post, "/Tasks/ChangeStatus")
        {
            Content = JsonContent.Create(new { id = 1, status = 2 })
        };
        request.Headers.Add("RequestVerificationToken", token);

        var response = await _client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(data.GetProperty("success").GetBoolean());
        Assert.Equal("Completada", data.GetProperty("label").GetString());

        using var invalidStatus = new HttpRequestMessage(HttpMethod.Post, "/Tasks/ChangeStatus")
        {
            Content = JsonContent.Create(new { id = 1, status = 99 })
        };
        invalidStatus.Headers.Add("RequestVerificationToken", token);
        Assert.Equal(HttpStatusCode.BadRequest, (await _client.SendAsync(invalidStatus)).StatusCode);

        using var missingTask = new HttpRequestMessage(HttpMethod.Post, "/Tasks/ChangeStatus")
        {
            Content = JsonContent.Create(new { id = 9999, status = 1 })
        };
        missingTask.Headers.Add("RequestVerificationToken", token);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.SendAsync(missingTask)).StatusCode);
    }

    private async Task<string> GetAntiforgeryTokenAsync(string path)
    {
        var response = await _client.GetAsync(path);
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync();
        var match = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(match.Success, $"No se encontró el token antiforgery en {path}");
        return match.Groups[1].Value;
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }
}

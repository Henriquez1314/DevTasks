# DevTasks

Aplicación web Full Stack para la administración de **proyectos y tareas**, construida con **C# / .NET 10**, **ASP.NET Core MVC**, **Razor**, **Entity Framework Core**, **PostgreSQL** y una **API REST documentada con Swagger/OpenAPI**.

> Proyecto de portafolio: pequeño, completo, funcional y preparado para publicar en GitHub. Sin autenticación ni dependencias frontend adicionales; diseño propio con CSS3 y JavaScript puro.

---

## 🎯 Objetivo

Demostrar de forma práctica conocimientos de desarrollo Full Stack con el ecosistema .NET:

- Modelado de dominio y relaciones con Entity Framework Core.
- Arquitectura por capas con inyección de dependencias.
- Vistas Razor con validaciones en cliente y servidor.
- API REST con DTOs, códigos HTTP correctos y documentación OpenAPI.
- Integración con PostgreSQL y migraciones versionadas.
- Pruebas unitarias y de integración del pipeline HTTP.
- Interfaz responsive con identidad visual propia.

---

## 🛠️ Tecnologías

| Capa | Tecnología |
| --- | --- |
| Lenguaje / Runtime | C# 12+, .NET 10 |
| Web | ASP.NET Core MVC, Razor Views, ASP.NET Core Web API |
| Datos | PostgreSQL, Entity Framework Core 9, Npgsql |
| Documentación API | Swashbuckle.AspNetCore (Swagger / OpenAPI 3) |
| Frontend | HTML5, CSS3 (variables CSS, Grid/Flexbox), JavaScript puro (Fetch API) |
| Validación | Data Annotations + atributo personalizado `AllowedEnumValueAttribute` |
| Pruebas | xUnit, EF Core InMemory, Microsoft.AspNetCore.Mvc.Testing |

**Paquetes NuGet principales:** `Microsoft.EntityFrameworkCore` 9.0.4, `Npgsql.EntityFrameworkCore.PostgreSQL` 9.0.4, `Microsoft.EntityFrameworkCore.Design` 9.0.4, `Swashbuckle.AspNetCore` 7.3.1.

---

## ✨ Funcionalidades

### Dashboard
- Total de proyectos y total de tareas.
- Tareas pendientes, en progreso y completadas.
- Porcentaje global de tareas completadas.
- Actividad reciente (últimas 6 tareas) y avance por proyecto.
- Todos los datos se obtienen de PostgreSQL a través de `IDashboardService`.

### Proyectos (CRUD completo)
- Crear, listar, consultar detalles, editar y eliminar.
- Campos: Id, Nombre, Descripción, Fecha de creación, Estado (`Activo`, `En pausa`, `Finalizado`).
- Tarjetas con progreso calculado a partir de sus tareas.
- Al eliminar un proyecto se eliminan sus tareas en cascada (FK con `ON DELETE CASCADE`).

### Tareas (CRUD completo)
- Crear, listar, consultar detalles, editar y eliminar.
- Campos: Id, Título, Descripción, Fecha de creación, Fecha límite, Estado, Prioridad, Proyecto relacionado.
- Estados: `Pendiente`, `En progreso`, `Completada`.
- Prioridades: `Baja`, `Media`, `Alta`.
- Cambio rápido de estado desde la tabla mediante `fetch` + token antiforgery.

### Búsqueda y filtros
- Filtrado por título (coincidencia parcial, sin distinción de mayúsculas), estado, prioridad y proyecto, combinables entre sí.
- Disponible tanto en la vista MVC (`/Tasks`) como en la API (`GET /api/tasks`).

### API REST
- DTOs de entrada/salida: las entidades de EF nunca se exponen directamente.
- Validación de modelos, existencia de proyectos, enums permitidos y fechas.
- Códigos HTTP: `200`, `201 Created`, `204 No Content`, `400 Bad Request`, `404 Not Found`.
- Documentación interactiva en `/swagger`.

---

## 🏗️ Arquitectura

Se aplica una separación simple de responsabilidades con inyección de dependencias:

```
Vistas Razor / Cliente (JS)  →  Controllers MVC
                                      │
Swagger / Clientes HTTP     →  Controllers Api  →  DTOs + MappingExtensions
                                      │
                            Services (lógica de negocio)
                                      │
                             DevTasksDbContext (EF Core)
                                      │
                                  PostgreSQL
```

- **Controllers**: solo gestionan solicitudes HTTP, validación de entrada, mensajes `TempData` y respuestas.
- **Services**: consultas, filtros, cálculo de métricas y reglas de integridad (`IProjectService`, `ITaskService`, `IDashboardService`).
- **DTOs / MappingExtensions**: contrato de la API y conversión explícita entidad ↔ DTO.
- **Data**: `DevTasksDbContext` (configuración de entidades, índices, relaciones) y `DbInitializer` (migraciones + datos demo).
- **GlobalUsings.cs**: alias `TaskEntity`, `Task` y `TaskStatus` para resolver la colisión entre la entidad `Task` / enum `TaskStatus` y `System.Threading.Tasks`.
- **Frontend**: `_Layout.cshtml` carga únicamente `wwwroot/css/site.css` y `wwwroot/js/site.js` (sin Bootstrap ni jQuery). Los archivos de `wwwroot/lib` son residuales de la plantilla inicial de Visual Studio y no se referencian.

---

## 📁 Estructura de carpetas

```
DevTasks/
├── DevTasks.slnx                       # Solución (.NET 10)
├── DevTasks/                           # Proyecto principal (MVC + API)
│   ├── Controllers/
│   │   ├── HomeController.cs           # Redirige al Dashboard
│   │   ├── DashboardController.cs
│   │   ├── ProjectsController.cs
│   │   ├── TasksController.cs          # Incluye ChangeStatus (AJAX)
│   │   └── Api/
│   │       ├── ProjectsApiController.cs
│   │       └── TasksApiController.cs
│   ├── Data/
│   │   ├── DevTasksDbContext.cs
│   │   ├── DbInitializer.cs            # Migraciones + seed de demostración
│   │   └── Migrations/                 # Migración InitialCreate + snapshot
│   ├── DTOs/
│   │   ├── ProjectDtos.cs
│   │   ├── TaskDtos.cs
│   │   └── MappingExtensions.cs
│   ├── Helpers/EnumExtensions.cs       # Etiquetas y clases CSS de badges
│   ├── Models/
│   │   ├── Project.cs
│   │   ├── Task.cs
│   │   ├── Enums/ (ProjectStatus, TaskStatus, TaskPriority)
│   │   └── Validation/AllowedEnumValueAttribute.cs
│   ├── Services/ (IProjectService, ProjectService, ITaskService, TaskService, IDashboardService, DashboardService)
│   ├── ViewModels/ (DashboardViewModel, TaskFilterViewModel)
│   ├── Views/ (Dashboard, Projects, Tasks, Home, Shared)
│   ├── wwwroot/css/site.css            # Tema morado personalizado
│   ├── wwwroot/js/site.js              # Sidebar, toasts, filtros, status, validación
│   ├── appsettings.json                # Cadena de conexión con placeholder
│   ├── Program.cs                      # DI, pipeline, Swagger, inicialización
│   └── GlobalUsings.cs
└── DevTasks.Tests/                     # xUnit: 24 pruebas
    ├── Services/                       # Lógica de negocio
    ├── Integration/HttpPipelineTests.cs # Rutas, vistas, formularios, API, Swagger
    ├── ValidationTests.cs
    └── DevTasksTestFactory.cs          # WebApplicationFactory + EF InMemory
```

---

## ✅ Requisitos

- **.NET 10 SDK** (verificado con 10.0.303).
- **Visual Studio 2026** (o VS Code / CLI `dotnet`).
- **PostgreSQL 16+** en ejecución local (o un servidor accesible).
- `dotnet-ef` 9.x para trabajar con migraciones (opcional, la app aplica migraciones al arrancar):
  ```bash
  dotnet tool install --global dotnet-ef --version 9.0.4
  ```

---

## 🗄️ Configuración de PostgreSQL

1. Crea la base de datos (ejemplo con `psql` o pgAdmin):

   ```sql
   CREATE DATABASE devtasks;
   ```

2. Configura la credencial **fuera del código fuente**. `appsettings.json` contiene únicamente un *placeholder* (`Password=CHANGE_ME`), nunca una contraseña real. Elige una de estas opciones:

   **Opción A — User Secrets (recomendada en Visual Studio 2026):**
   ```bash
   cd DevTasks
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=devtasks;Username=TU_USUARIO;Password=TU_PASSWORD"
   ```

   **Opción B — Variable de entorno:**
   ```powershell
   $env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=devtasks;Username=TU_USUARIO;Password=TU_PASSWORD"
   ```

   En Visual Studio 2026: clic derecho sobre el proyecto → **Manage User Secrets**.

> Al iniciar la aplicación se aplican las migraciones pendientes y, si la base de datos está vacía, se cargan **3 proyectos y 8 tareas de demostración** (`DbInitializer`). Si PostgreSQL no está disponible, la aplicación registra un error crítico y **falla explícitamente** en lugar de simular datos.

---

## 🚀 Migraciones

Las migraciones ya están generadas en `DevTasks/Data/Migrations`. Para aplicarlas manualmente:

```bash
dotnet ef database update --project DevTasks/DevTasks.csproj --startup-project DevTasks/DevTasks.csproj
```

Para crear una nueva migración tras modificar entidades:

```bash
dotnet ef migrations add NombreCambio --project DevTasks/DevTasks.csproj --startup-project DevTasks/DevTasks.csproj --output-dir Data/Migrations
```

---

## ▶️ Ejecución

### Desde Visual Studio 2026
1. Abrir `DevTasks.slnx`.
2. Configurar las credenciales en **Manage User Secrets** (ver sección anterior).
3. Seleccionar el perfil `https` y pulsar **F5**.
4. Navegar a `https://localhost:7069` (o `http://localhost:5299` con el perfil `http`).
5. Documentación de la API: `https://localhost:7069/swagger`.

### Desde la línea de comandos
```bash
dotnet restore DevTasks.slnx
dotnet build DevTasks.slnx
dotnet run --project DevTasks/DevTasks.csproj --launch-profile https
dotnet test DevTasks.slnx
```

---

## 🔌 Endpoints de la API

Base: `/api`

### Proyectos

| Método | Ruta | Descripción | Respuestas |
| --- | --- | --- | --- |
| `GET` | `/api/projects` | Lista proyectos (filtro opcional `?status=Active`) | 200 |
| `GET` | `/api/projects/{id}` | Detalle de un proyecto | 200, 404 |
| `POST` | `/api/projects` | Crea un proyecto | 201, 400 |
| `PUT` | `/api/projects/{id}` | Actualiza un proyecto | 200, 400, 404 |
| `DELETE` | `/api/projects/{id}` | Elimina proyecto y sus tareas | 204, 404 |

**Ejemplo `POST /api/projects`:**
```json
{
  "name": "Nuevo portal",
  "description": "Migración de la intranet",
  "status": "Active"
}
```

### Tareas

| Método | Ruta | Descripción | Respuestas |
| --- | --- | --- | --- |
| `GET` | `/api/tasks` | Lista con filtros `?title=&status=&priority=&projectId=` | 200 |
| `GET` | `/api/tasks/{id}` | Detalle de una tarea | 200, 404 |
| `POST` | `/api/tasks` | Crea una tarea | 201, 400 |
| `PUT` | `/api/tasks/{id}` | Actualiza una tarea | 200, 400, 404 |
| `PATCH` | `/api/tasks/{id}/status` | Cambia solo el estado | 200, 400, 404 |
| `DELETE` | `/api/tasks/{id}` | Elimina una tarea | 204, 404 |

**Ejemplo `POST /api/tasks`:**
```json
{
  "title": "Revisar validaciones",
  "description": "Comprobar DTOs y formularios",
  "dueDate": "2026-12-30",
  "status": "Pending",
  "priority": "High",
  "projectId": 1
}
```

Los enums se aceptan como texto (`"Pending"`, `"InProgress"`, `"Completed"`; `"Low"`, `"Medium"`, `"High"`) o valor numérico, y las respuestas incluyen `statusLabel`, `priorityLabel` y `projectName`.

### Rutas MVC
`/` → `/Dashboard`, `/Projects`, `/Projects/Create`, `/Projects/Details/{id}`, `/Projects/Edit/{id}`, `/Projects/Delete/{id}`, `/Tasks` (con filtros por query string), `/Tasks/Create`, `/Tasks/Details/{id}`, `/Tasks/Edit/{id}`, `/Tasks/Delete/{id}`, `POST /Tasks/ChangeStatus`, `/swagger`.

---

## 🧪 Pruebas

Comandos ejecutados:

```bash
dotnet build DevTasks.slnx          # 0 advertencias, 0 errores
dotnet test DevTasks.slnx           # 24/24 superadas
```

Cobertura:
- **16 pruebas unitarias** (`TaskService`, `ProjectService`, `DashboardService`, validaciones de DTOs y enums) con EF Core InMemory.
- **8 pruebas de integración HTTP** con `WebApplicationFactory`: redirección y render del Dashboard, filtros de tareas, listado/detalle de proyectos, Swagger JSON, CRUD y validaciones de ambos controladores API, formularios MVC con antiforgery y endpoint AJAX `ChangeStatus`.

> **Nota de transparencia:** en el entorno donde se desarrolló el proyecto no había un servidor PostgreSQL en ejecución, por lo que **no se ejecutaron pruebas de integración contra PostgreSQL real**. Las pruebas HTTP sustituyen únicamente el proveedor de EF Core en el host de pruebas; la aplicación en ejecución usa Npgsql y aplica la migración `InitialCreate` al arrancar. Para validar la conexión real, configura PostgreSQL según la sección anterior y ejecuta la aplicación.

---

## 📸 Capturas de pantalla

Pendientes de incorporar:

- [ ] Dashboard con métricas y actividad reciente
- [ ] Listado de tareas con filtros y cambio rápido de estado
- [ ] Tarjetas de proyectos
- [ ] Formulario de creación de tarea
- [ ] Documentación Swagger / OpenAPI
- [ ] Vista responsive en móvil

---

## 🔐 Seguridad y buenas prácticas

- Sin credenciales en el repositorio: `appsettings.json` usa un placeholder y `.gitignore` excluye secretos y artefactos de compilación.
- Protección antiforgery en todos los formularios POST y en el endpoint AJAX de cambio de estado.
- Validación en servidor (Data Annotations + `AllowedEnumValueAttribute` + comprobación de existencia de proyectos) y en cliente (HTML5 + `site.js`).
- Entidades EF encapsuladas detrás de DTOs en la API.
- Mensajes de error claros para el usuario y respuestas HTTP semánticas.

---

## 👤 Autor

Proyecto de portafolio **DevTasks** · C# / .NET 10 / ASP.NET Core MVC / PostgreSQL.

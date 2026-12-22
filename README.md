# DevTasks

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC%20%2B%20Web%20API-0F53A6?logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?logo=postgresql&logoColor=white)
![EF Core 9](https://img.shields.io/badge/Entity%20Framework%20Core-9.0-4B33A8)
![Swagger / OpenAPI](https://img.shields.io/badge/Swagger-OpenAPI%203-85EA2D?logo=swagger&logoColor=black)
![xUnit](https://img.shields.io/badge/Tests-xUnit%20%7C%2024%20passed-2E7D32)

Aplicación web **Full Stack** para la administración de **proyectos y tareas**, desarrollada con **C# / .NET 10**, **ASP.NET Core MVC**, **Razor**, **Entity Framework Core**, **PostgreSQL** y una **API REST documentada con Swagger / OpenAPI**.

> Proyecto de portafolio: una solución completa y autocontenida, sin autenticación ni dependencias frontend adicionales. Interfaz responsive construida con HTML5, CSS3 y JavaScript puro.

---

## Tabla de contenido

- [Descripción del proyecto](#descripción-del-proyecto)
- [Funcionalidades principales](#funcionalidades-principales)
- [Tecnologías utilizadas](#tecnologías-utilizadas)
- [Arquitectura y organización](#arquitectura-y-organización)
- [Cómo funciona el sistema](#cómo-funciona-el-sistema)
- [Capturas de pantalla](#capturas-de-pantalla)
- [Requisitos previos](#requisitos-previos)
- [Configuración de PostgreSQL y User Secrets](#configuración-de-postgresql-y-user-secrets)
- [Ejecución local](#ejecución-local)
- [Migraciones](#migraciones)
- [Pruebas automatizadas](#pruebas-automatizadas)
- [API REST y Swagger](#api-rest-y-swagger)
- [Seguridad y buenas prácticas](#seguridad-y-buenas-prácticas)
- [Autor y enlaces](#autor-y-enlaces)

---

## Descripción del proyecto

### Problema que resuelve

Cuando se gestionan varios proyectos simultáneamente, distribuir tareas, saber en qué estado se encuentra cada una y medir el avance real suele depender de hojas de cálculo o herramientas dispersas. **DevTasks** centraliza proyectos y tareas en una única aplicación web con datos persistidos en PostgreSQL, ofreciendo tanto una interfaz visual para el uso diario como una API REST para consultas e integraciones.

### Objetivo

Construir una aplicación completa con el ecosistema .NET que demuestre, de forma práctica y verificable:

- Modelado de dominio y relaciones con Entity Framework Core y migraciones versionadas.
- Separación de responsabilidades con inyección de dependencias (controladores, servicios, DTOs y acceso a datos).
- Vistas Razor con validaciones en cliente y servidor y una interfaz responsive con identidad visual propia.
- API REST con DTOs, códigos HTTP semánticos y documentación interactiva OpenAPI.
- Persistencia real en PostgreSQL, sin bases de datos simuladas en la aplicación en ejecución.
- Cobertura de pruebas unitarias y de integración del pipeline HTTP.

### Alcance

La aplicación no implementa autenticación ni autorización de usuarios: está pensada como gestor de espacio de trabajo individual y como proyecto de demostración técnica.

---

## Funcionalidades principales

### Dashboard y estadísticas

Vista principal (`/Dashboard`) con métricas calculadas en tiempo real desde PostgreSQL a través de `IDashboardService`:

- Total de proyectos y total de tareas.
- Tareas **pendientes**, **en progreso** y **completadas**.
- Porcentaje global de completación.
- **Actividad reciente** (últimas 6 tareas registradas, con proyecto y estado).
- **Avance por proyecto** (tareas completadas sobre el total, hasta 5 proyectos).
- Accesos directos a la creación de proyectos/tareas y filtros por estado desde las tarjetas.

### Gestión de proyectos

CRUD completo desde `/Projects`:

- Crear, listar, consultar detalles, editar y eliminar proyectos.
- Campos: nombre, descripción, fecha de creación y estado (`Activo`, `En pausa`, `Finalizado`).
- Tarjetas con número de tareas, fecha de creación, barra de progreso y acciones.
- Detalle de proyecto con el listado de sus tareas asociadas.
- Al eliminar un proyecto, sus tareas se eliminan en cascada mediante la clave foránea `ON DELETE CASCADE`.

### Gestión de tareas

CRUD completo desde `/Tasks`:

- Crear, listar, consultar detalles, editar y eliminar tareas.
- Campos: título, descripción, fecha de creación, fecha límite (opcional), estado, prioridad y proyecto relacionado.
- **Cambio rápido de estado** directamente desde la tabla mediante `fetch` y token antiforgery (`POST /Tasks/ChangeStatus`), sin recargar la página.

### Estados y prioridades

| Enumeración | Valores | Etiquetas en la interfaz |
| --- | --- | --- |
| `ProjectStatus` | `Active`, `OnHold`, `Completed` | Activo, En pausa, Finalizado |
| `TaskStatus` | `Pending`, `InProgress`, `Completed` | Pendiente, En progreso, Completada |
| `TaskPriority` | `Low`, `Medium`, `High` | Baja, Media, Alta |

Los enums se almacenan como texto en PostgreSQL (`HasConversion<string>()`), se aceptan como cadena o valor numérico en la API y cuentan con etiquetas y estilos de *badge* centralizados en `Helpers/EnumExtensions.cs`.

### Filtros y búsqueda

- Coincidencia parcial por **título** sin distinción de mayúsculas.
- Filtros combinables por **estado**, **prioridad** y **proyecto**.
- Disponibles tanto en la vista MVC (`GET /Tasks`) como en la API (`GET /api/tasks`), con botón para limpiar los criterios.

### API REST

- Contrato explícito basado en DTOs: las entidades de Entity Framework nunca se exponen directamente.
- Respuestas con `statusLabel`, `priorityLabel`, `projectName` y `taskCount` según corresponda.
- Códigos HTTP: `200 OK`, `201 Created`, `204 No Content`, `400 Bad Request`, `404 Not Found` y `503 Service Unavailable` ante fallos de PostgreSQL en rutas `/api`.
- Documentación interactiva generada con Swashbuckle en `/swagger` y especificación JSON en `/swagger/v1/swagger.json`.

### Validaciones y persistencia

- Validaciones en servidor con **Data Annotations** y el atributo personalizado `AllowedEnumValueAttribute` (impide valores de enum arbitrarios).
- Comprobación de existencia del proyecto antes de crear o actualizar tareas, y rechazo de fechas límite anteriores a hoy.
- Validación en cliente con HTML5 y `wwwroot/js/site.js`.
- Persistencia real en **PostgreSQL** con migraciones, relaciones, índices y fecha límite normalizada a UTC para columnas `timestamp with time zone`.

---

## Tecnologías utilizadas

| Capa | Tecnología | Uso en el proyecto |
| --- | --- | --- |
| Lenguaje / Runtime | C#, .NET 10 (`net10.0`) | Solución y aplicación web |
| Web | ASP.NET Core MVC, Razor Views, ASP.NET Core Web API | Interfaz web y endpoints REST |
| Datos | PostgreSQL, Entity Framework Core 9, Npgsql | Persistencia relacional y migraciones |
| Documentación API | Swashbuckle.AspNetCore 7.3.1 (Swagger / OpenAPI 3) | Documentación interactiva de la API |
| Frontend | HTML5, CSS3 (variables, Grid/Flexbox), JavaScript puro (Fetch API) | Diseño responsive, filtros, cambio rápido de estado y notificaciones |
| Validación | Data Annotations + `AllowedEnumValueAttribute` | Validación de formularios y DTOs |
| Pruebas | xUnit, EF Core InMemory, `Microsoft.AspNetCore.Mvc.Testing` | 24 pruebas unitarias y de integración HTTP |

**Paquetes NuGet principales:** `Microsoft.EntityFrameworkCore` 9.0.4, `Npgsql.EntityFrameworkCore.PostgreSQL` 9.0.4, `Microsoft.EntityFrameworkCore.Design` 9.0.4, `Swashbuckle.AspNetCore` 7.3.1.

---

## Arquitectura y organización

La aplicación sigue una separación simple de responsabilidades con inyección de dependencias:

```text
Navegador (Razor / JS)  ──►  Controllers MVC  ──┐
                                                 ├──►  Services (lógica de negocio)  ──►  DevTasksDbContext (EF Core)  ──►  PostgreSQL
Clientes HTTP / Swagger ──►  Controllers Api ──┘         ▲
                                   │                     │
                                   └──►  DTOs + MappingExtensions
```

- **Controllers**: gestionan solicitudes HTTP, validación de entrada, mensajes `TempData` y respuestas. Los controladores de API devuelven DTOs; los MVC renderizan vistas Razor.
- **Services** (`IProjectService`, `ITaskService`, `IDashboardService`): consultas, filtros, cálculo de métricas y reglas de integridad.
- **DTOs / MappingExtensions**: definen el contrato de la API y realizan la conversión explícita entre entidades y DTOs.
- **Data**: `DevTasksDbContext` configura entidades, relaciones, longitudes e índices; `DbInitializer` aplica migraciones y carga datos de demostración si la base de datos está vacía.
- **Models**: entidades `Project` y `Task` (alias global `TaskEntity` para evitar colisiones con `System.Threading.Tasks.Task`), enumeraciones y validaciones.
- **wwwroot**: `css/site.css` (tema morado personalizado) y `js/site.js` (barra lateral, filtros, cambio de estado, envío de formularios y notificaciones). No se cargan Bootstrap ni jQuery; los archivos residuales de `wwwroot/lib` de la plantilla inicial no se referencian.

### Estructura del repositorio

```text
DevTasks/                                # Raíz del repositorio
├── README.md
├── .gitignore
├── DevTasks.slnx                        # Solución (.NET 10)
├── DevTasks/                            # Proyecto principal (MVC + API)
│   ├── Controllers/
│   │   ├── HomeController.cs            # Redirige al Dashboard
│   │   ├── DashboardController.cs
│   │   ├── ProjectsController.cs
│   │   ├── TasksController.cs           # Incluye ChangeStatus (AJAX)
│   │   └── Api/
│   │       ├── ProjectsApiController.cs
│   │       └── TasksApiController.cs
│   ├── Data/
│   │   ├── DevTasksDbContext.cs
│   │   ├── DbInitializer.cs             # Migraciones + datos de demostración
│   │   └── Migrations/                  # InitialCreate + snapshot del modelo
│   ├── DTOs/                            # ProjectDtos, TaskDtos, MappingExtensions
│   ├── Helpers/EnumExtensions.cs        # Etiquetas y clases CSS de badges
│   ├── Models/
│   │   ├── Project.cs
│   │   ├── Task.cs
│   │   ├── Enums/                       # ProjectStatus, TaskStatus, TaskPriority
│   │   └── Validation/AllowedEnumValueAttribute.cs
│   ├── Services/                        # Interfaces e implementaciones de negocio
│   ├── ViewModels/                      # DashboardViewModel, TaskFilterViewModel
│   ├── Views/                           # Dashboard, Projects, Tasks, Shared
│   ├── wwwroot/css/site.css             # Tema visual personalizado
│   ├── wwwroot/js/site.js               # Interactividad del cliente
│   ├── screenshots/                     # Capturas de pantalla del proyecto
│   ├── appsettings.json                 # Cadena de conexión con placeholder
│   ├── Program.cs                       # DI, pipeline HTTP, Swagger e inicialización
│   └── GlobalUsings.cs
└── DevTasks.Tests/                      # 24 pruebas con xUnit
    ├── Services/                        # Pruebas unitarias de servicios
    ├── Integration/HttpPipelineTests.cs # Rutas, vistas, formularios, API y Swagger
    ├── ValidationTests.cs
    ├── DevTasksTestFactory.cs           # WebApplicationFactory + EF InMemory
    └── TestDbContextFactory.cs
```

---

## Cómo funciona el sistema

1. **Arranque**: `Program.cs` lee `ConnectionStrings:DefaultConnection` (desde User Secrets o variable de entorno), registra `DevTasksDbContext` con el proveedor Npgsql y los servicios de negocio, y configura MVC, Swagger y el pipeline HTTP.
2. **Inicialización de la base de datos**: `DbInitializer.InitializeAsync` aplica las migraciones pendientes con `MigrateAsync()` y, solo si la tabla de proyectos está vacía, inserta **3 proyectos y 8 tareas de demostración**. Si PostgreSQL no responde o las credenciales son incorrectas, la aplicación registra un error crítico y **falla explícitamente** en lugar de usar datos simulados.
3. **Solicitudes web**: las rutas MVC renderizan vistas Razor con los datos devueltos por los servicios. Las acciones POST incluyen protección antiforgery; el cambio rápido de estado se envía por `fetch` a `/Tasks/ChangeStatus` y actualiza el *badge* sin recargar.
4. **Solicitudes API**: los controladores bajo `/api` validan los DTOs, delegan en los servicios y serializan DTOs de respuesta. Los errores de PostgreSQL en rutas `/api` se convierten en una respuesta JSON `503` que no expone la cadena de conexión.
5. **Fechas**: `TaskService.NormalizeToUtc` convierte `DueDate` a `DateTimeKind.Utc`, requisito de Npgsql para columnas `timestamp with time zone`.

---

## Capturas de pantalla

Las imágenes muestran la aplicación con los datos iniciales de demostración cargados por `DbInitializer` (**3 proyectos / 8 tareas**).

### Dashboard: resumen y métricas generales

![Dashboard de DevTasks con total de proyectos, tareas y estados](DevTasks/screenshots/Captura%20de%20pantalla%202026-12-22%20121247.png)

Vista `/Dashboard` con las tarjetas de estadísticas (3 proyectos, 8 tareas, 3 pendientes, 2 en progreso y 3 completadas), accesos directos a «Nuevo proyecto» y «Nueva tarea», enlaces de filtrado por estado, navegación lateral y acceso a la documentación de la API.

### Listado de proyectos y progreso

![Tarjetas de proyectos con estado, número de tareas, progreso y acciones](DevTasks/screenshots/Captura%20de%20pantalla%202026-12-22%20121303.png)

Vista `/Projects` con las tarjetas de los tres proyectos de demostración («API de gestión interna», «Rediseño del sitio web» y «App móvil de reportes»). Cada tarjeta muestra el estado (`Activo` / `En pausa`), la descripción, el número de tareas, la fecha de creación, la barra de progreso calculada a partir de sus tareas completadas y los botones de detalles, edición y eliminación.

### Listado de tareas, filtros y cambio rápido de estado

![Tabla de tareas con filtros por título, proyecto, estado y prioridad](DevTasks/screenshots/Captura%20de%20pantalla%202026-12-22%20121314.png)

Vista `/Tasks` con los 8 resultados y el panel de filtros combinables (búsqueda por título, proyecto, estado y prioridad, con botones «Filtrar» y «Limpiar»). La tabla muestra título, proyecto, selector de estado para cambio inmediato, prioridad, fecha límite y acciones de detalles, edición y eliminación.

---

## Requisitos previos

- **.NET 10 SDK** (verificado con 10.0.303).
- **Visual Studio 2026**, VS Code o la CLI de `dotnet`.
- **PostgreSQL** en ejecución (verificado con PostgreSQL 18.7; compatible con 16+) y, opcionalmente, **pgAdmin 4** para inspeccionar la base de datos.
- **`dotnet-ef` 9.x** para aplicar o crear migraciones manualmente (opcional, porque la aplicación las aplica al arrancar):

  ```bash
  dotnet tool install --global dotnet-ef --version 9.0.4
  ```

---

## Configuración de PostgreSQL y User Secrets

### 1. Crear la base de datos

```sql
CREATE DATABASE "DevTasksDb";
```

Puedes ejecutar este comando con `psql` o desde pgAdmin 4. El nombre y el puerto predeterminados se encuentran en `DevTasks/appsettings.json`: `Host=localhost;Port=5432;Database=DevTasksDb;Username=postgres;...`.

### 2. Configurar la credencial fuera del repositorio

`appsettings.json` contiene únicamente un valor de ejemplo (`Password=CHANGE_ME`), **nunca una contraseña real**. El proyecto declara `<UserSecretsId>devtasks-portfolio-2026</UserSecretsId>`, por lo que los secretos se guardan fuera del árbol del repositorio en `%APPDATA%\Microsoft\UserSecrets\devtasks-portfolio-2026\secrets.json` (excluido por `.gitignore`).

**Opción A — User Secrets (recomendada para desarrollo local):**

```bash
cd DevTasks
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=DevTasksDb;Username=postgres;Password=TU_PASSWORD"
```

En Visual Studio 2026 también puedes usar **clic derecho sobre el proyecto → Manage User Secrets**.

**Opción B — Variable de entorno (útil para producción o contenedores):**

```powershell
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=DevTasksDb;Username=postgres;Password=TU_PASSWORD"
```

> Sustituye `TU_PASSWORD` por la contraseña de tu usuario de PostgreSQL. La variable de entorno tiene prioridad sobre `appsettings.json` y User Secrets; en producción, inyecta la cadena mediante variables de entorno o un gestor de secretos, sin versionarla nunca.

---

## Ejecución local

### Desde la línea de comandos

```powershell
dotnet restore DevTasks.slnx
dotnet build DevTasks.slnx
$env:ASPNETCORE_ENVIRONMENT = "Development"   # necesario para cargar User Secrets
dotnet run --project DevTasks/DevTasks.csproj --launch-profile https
```

Perfiles definidos en `DevTasks/Properties/launchSettings.json`:

| Perfil | URL |
| --- | --- |
| `https` (predeterminado) | `https://localhost:7069` y `http://localhost:5299` |
| `http` | `http://localhost:5299` |

- Aplicación: `https://localhost:7069` (redirige a `/Dashboard`).
- Documentación interactiva de la API: `https://localhost:7069/swagger`.
- Especificación OpenAPI: `https://localhost:7069/swagger/v1/swagger.json`.

Si ejecutas sin perfil, puedes indicar el puerto con `dotnet run --project DevTasks/DevTasks.csproj --urls "http://localhost:5188"`.

### Desde Visual Studio 2026

1. Abrir `DevTasks.slnx`.
2. Configurar la credencial en **Manage User Secrets** (sección anterior).
3. Seleccionar el perfil `https` y pulsar **F5**.
4. Navegar a `https://localhost:7069` o a `https://localhost:7069/swagger`.

> En el entorno `Development` se habilitan Swagger y la página de errores de desarrollador; fuera de `Development` se usan `/Home/Error` y HSTS.

---

## Migraciones

La migración **`20261222163948_InitialCreate`** está incluida en `DevTasks/Data/Migrations` y crea:

- Tabla **`Projects`**: `Id`, `Name` (obligatorio, máx. 100), `Description` (máx. 500), `Status` (texto, máx. 20), `CreatedAt` (`NOW()`).
- Tabla **`Tasks`**: `Id`, `Title` (obligatorio, máx. 150), `Description` (máx. 1000), `CreatedAt` (`NOW()`), `DueDate`, `Status` y `Priority` (texto), `ProjectId` con clave foránea `FK_Tasks_Projects_ProjectId` y `ON DELETE CASCADE`.
- Índices `IX_Tasks_ProjectId`, `IX_Tasks_Status`, `IX_Tasks_Priority` e `IX_Tasks_DueDate`, además de **`__EFMigrationsHistory`**.

Aunque la aplicación aplica las migraciones pendientes al arrancar, también puedes ejecutarlas manualmente:

```bash
dotnet ef database update --project DevTasks/DevTasks.csproj --startup-project DevTasks/DevTasks.csproj
```

Para generar una nueva migración tras modificar las entidades:

```bash
dotnet ef migrations add NombreCambio --project DevTasks/DevTasks.csproj --startup-project DevTasks/DevTasks.csproj --output-dir Data/Migrations
```

---

## Pruebas automatizadas

```bash
dotnet build DevTasks.slnx          # 0 advertencias, 0 errores
dotnet test DevTasks.slnx           # 24/24 superadas
```

Cobertura con **xUnit**:

- **16 pruebas unitarias** sobre `TaskService`, `ProjectService`, `DashboardService`, validación de DTOs y `AllowedEnumValueAttribute`.
- **8 pruebas de integración HTTP** con `WebApplicationFactory`: redirección y renderizado del Dashboard, filtros de tareas, listado y detalle de proyectos, documento Swagger JSON, CRUD y validaciones de los controladores API, formularios MVC con antiforgery y endpoint AJAX `ChangeStatus`.

> Las pruebas utilizan **EF Core InMemory únicamente en el host de pruebas** (`TestDbContextFactory` / `DevTasksTestFactory`) para que `dotnet test` sea reproducible sin depender de un servidor externo. La aplicación en ejecución emplea exclusivamente Npgsql contra PostgreSQL.

### Verificación realizada contra PostgreSQL real (`DevTasksDb`)

Comprobado con un servidor PostgreSQL 18.7 local en `localhost:5432` y la credencial configurada en User Secrets:

- `dotnet ef database update` aplicó `20261222163948_InitialCreate`; tablas, claves, relación en cascada e índices verificados en PostgreSQL / pgAdmin 4.
- Arranque de la aplicación con carga de **3 proyectos / 8 tareas** de demostración.
- CRUD comprobado por API REST (`POST`, `GET`, `PUT`, `PATCH`, `DELETE`) y por formularios MVC con antiforgery, incluidos filtros combinados, validación `400` de proyecto inexistente y eliminación en cascada (`204` → `404`).
- Persistencia confirmada tras detener y reiniciar la aplicación: los registros permanecen y el *seed* no duplica datos.
- Fallo de conexión comprobado con una credencial incorrecta: la aplicación falla explícitamente sin recurrir a datos simulados.

---

## API REST y Swagger

Base de la API: `/api`. Los enums se aceptan como texto (`"Pending"`, `"InProgress"`, `"Completed"`; `"Low"`, `"Medium"`, `"High"`; `"Active"`, `"OnHold"`, `"Completed"`) o como valor numérico.

### Proyectos

| Método | Ruta | Descripción | Respuestas |
| --- | --- | --- | --- |
| `GET` | `/api/projects` | Lista proyectos (filtro opcional `?status=Active`) | `200` |
| `GET` | `/api/projects/{id}` | Detalle de un proyecto | `200`, `404` |
| `POST` | `/api/projects` | Crea un proyecto | `201`, `400` |
| `PUT` | `/api/projects/{id}` | Actualiza un proyecto | `200`, `400`, `404` |
| `DELETE` | `/api/projects/{id}` | Elimina un proyecto y sus tareas en cascada | `204`, `404` |

**Ejemplo de `POST /api/projects`:**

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
| `GET` | `/api/tasks` | Lista con filtros combinables `?title=&status=&priority=&projectId=` | `200` |
| `GET` | `/api/tasks/{id}` | Detalle de una tarea | `200`, `404` |
| `POST` | `/api/tasks` | Crea una tarea asociada a un proyecto existente | `201`, `400` |
| `PUT` | `/api/tasks/{id}` | Actualiza una tarea | `200`, `400`, `404` |
| `PATCH` | `/api/tasks/{id}/status` | Cambia únicamente el estado de la tarea | `200`, `400`, `404` |
| `DELETE` | `/api/tasks/{id}` | Elimina una tarea | `204`, `404` |

**Ejemplo de `POST /api/tasks`:**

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

**Ejemplo de `PATCH /api/tasks/1/status`:**

```json
{
  "status": "InProgress"
}
```

### Rutas MVC principales

`/` → `/Dashboard`, `/Projects`, `/Projects/Create`, `/Projects/Details/{id}`, `/Projects/Edit/{id}`, `/Projects/Delete/{id}`, `/Tasks` (con filtros por *query string*), `/Tasks/Create`, `/Tasks/Details/{id}`, `/Tasks/Edit/{id}`, `/Tasks/Delete/{id}` y `POST /Tasks/ChangeStatus`.

### Swagger / OpenAPI

Con la aplicación en ejecución en entorno `Development`, abre `https://localhost:7069/swagger` para explorar y probar todos los endpoints desde el navegador. El documento OpenAPI 3 se sirve en `/swagger/v1/swagger.json` y se genera a partir de los atributos `[ProducesResponseType]` y los comentarios XML de los controladores.

---

## Seguridad y buenas prácticas

- **Sin credenciales versionadas**: `appsettings.json` usa un placeholder, la contraseña real se guarda en User Secrets y `.gitignore` excluye `secrets.json`, `.env` y configuraciones locales.
- **Antiforgery** en todos los formularios POST de MVC y en el endpoint AJAX `ChangeStatus`.
- **Validación en servidor y cliente**: Data Annotations, `AllowedEnumValueAttribute`, comprobación de existencia de proyectos, rango de fechas y validación HTML5 / `site.js`.
- **Encapsulación con DTOs**: las entidades de EF Core no se exponen directamente en la API.
- **Manejo de errores de base de datos**: respuestas JSON `503` en rutas `/api` sin exponer detalles de la cadena de conexión; registro de errores en logs del servidor.

---

## Autor y enlaces

**DevTasks** · Proyecto de portafolio de desarrollo Full Stack con C# / .NET 10, ASP.NET Core MVC, Entity Framework Core y PostgreSQL.

- Documentación de la API (local): `https://localhost:7069/swagger`
- Repositorio: sin URL pública configurada en el entorno de desarrollo; añade aquí el enlace al publicar el proyecto en GitHub.

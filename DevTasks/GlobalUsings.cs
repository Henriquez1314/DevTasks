// Alias globales para resolver las colisiones de nombres con System.Threading.Tasks:
// - Task / TaskStatus existen tanto en .NET como en el dominio de DevTasks.
// - TaskEntity es la entidad de dominio; Task y TaskStatus sin calificar son los de .NET.
global using Task = System.Threading.Tasks.Task;
global using TaskEntity = DevTasks.Models.Task;
global using TaskStatus = DevTasks.Models.Enums.TaskStatus;

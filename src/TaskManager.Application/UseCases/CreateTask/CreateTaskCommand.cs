namespace TaskManager.Application.UseCases.CreateTask;

public record CreateTaskCommand(string Titulo, Guid ProjetoId, string? Descricao = null);

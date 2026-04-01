using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.UseCases.CreateTask;

public class CreateTaskHandler(ITaskRepository repo, INotificationService notifications)
{
    public async Task<TaskItem> Handle(CreateTaskCommand command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var task = TaskItem.Criar(command.Titulo, command.ProjetoId, command.Descricao);
        await repo.AddAsync(task, ct);
        await notifications.NotificarCriacaoAsync(task, ct);
        return task;
    }
}

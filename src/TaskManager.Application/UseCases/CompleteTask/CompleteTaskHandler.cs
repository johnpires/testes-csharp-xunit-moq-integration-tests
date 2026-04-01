using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.UseCases.CompleteTask;

public class CompleteTaskHandler(ITaskRepository repo, INotificationService notifications)
{
    public async Task Handle(CompleteTaskCommand command, CancellationToken ct = default)
    {
        var task = await repo.BuscarPorIdAsync(command.TaskId, ct)
            ?? throw new KeyNotFoundException($"Tarefa {command.TaskId} não encontrada.");

        task.Completar();
        await repo.UpdateAsync(task, ct);
        await notifications.NotificarConclusaoAsync(task, ct);
    }
}

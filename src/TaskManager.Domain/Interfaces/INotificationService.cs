using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Interfaces;

public interface INotificationService
{
    Task NotificarCriacaoAsync(TaskItem task, CancellationToken ct = default);
    Task NotificarConclusaoAsync(TaskItem task, CancellationToken ct = default);
}

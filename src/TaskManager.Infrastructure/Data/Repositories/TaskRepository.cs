using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Data.Repositories;

public class TaskRepository(AppDbContext context) : ITaskRepository
{
    public async Task<TaskItem?> BuscarPorIdAsync(Guid id, CancellationToken ct = default)
        => await context.Tasks.FindAsync([id], ct);

    public async Task<IEnumerable<TaskItem>> BuscarPorProjetoAsync(Guid projetoId, CancellationToken ct = default)
        => await context.Tasks
            .Where(t => t.ProjetoId == projetoId)
            .ToListAsync(ct);

    public async Task AddAsync(TaskItem task, CancellationToken ct = default)
    {
        context.Tasks.Add(task);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(TaskItem task, CancellationToken ct = default)
    {
        context.Tasks.Update(task);
        await context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var task = await BuscarPorIdAsync(id, ct);
        if (task is not null)
        {
            context.Tasks.Remove(task);
            await context.SaveChangesAsync(ct);
        }
    }
}

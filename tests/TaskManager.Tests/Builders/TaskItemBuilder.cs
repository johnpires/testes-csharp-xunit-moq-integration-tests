using TaskManager.Domain.Entities;

namespace TaskManager.Tests.Builders;

public static class TaskItemBuilder
{
    public static TaskItem Padrao(Guid? projetoId = null) =>
        TaskItem.Criar("Tarefa padrão", projetoId ?? Guid.NewGuid());

    public static TaskItem Concluida(Guid? projetoId = null)
    {
        var task = Padrao(projetoId);
        task.Completar();
        return task;
    }

    public static TaskItem Cancelada(Guid? projetoId = null)
    {
        var task = Padrao(projetoId);
        task.Cancelar();
        return task;
    }
}

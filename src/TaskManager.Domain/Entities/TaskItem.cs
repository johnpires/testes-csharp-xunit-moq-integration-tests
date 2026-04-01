using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

public class TaskItem
{
    public Guid Id { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public TaskItemStatus Status { get; private set; }
    public Guid ProjetoId { get; private set; }
    public Guid? AtribuidoParaId { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime? ConcluidoEm { get; private set; }

    private TaskItem() { } // EF Core

    public static TaskItem Criar(string titulo, Guid projetoId, string? descricao = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(titulo, nameof(titulo));
        if (projetoId == Guid.Empty)
            throw new ArgumentException("ProjetoId não pode ser vazio.", nameof(projetoId));

        return new TaskItem
        {
            Id = Guid.NewGuid(),
            Titulo = titulo.Trim(),
            Descricao = descricao,
            ProjetoId = projetoId,
            Status = TaskItemStatus.Pendente,
            CriadoEm = DateTime.UtcNow
        };
    }

    public void Completar()
    {
        if (Status == TaskItemStatus.Concluida)
            throw new InvalidOperationException("Tarefa já está concluída.");

        if (Status == TaskItemStatus.Cancelada)
            throw new InvalidOperationException("Não é possível concluir uma tarefa cancelada.");

        Status = TaskItemStatus.Concluida;
        ConcluidoEm = DateTime.UtcNow;
    }

    public void Cancelar()
    {
        if (Status == TaskItemStatus.Concluida)
            throw new InvalidOperationException("Não é possível cancelar uma tarefa já concluída.");

        Status = TaskItemStatus.Cancelada;
    }

    public void AtribuirPara(Guid usuarioId)
    {
        if (usuarioId == Guid.Empty)
            throw new ArgumentException("UsuarioId não pode ser vazio.", nameof(usuarioId));

        AtribuidoParaId = usuarioId;
    }
}

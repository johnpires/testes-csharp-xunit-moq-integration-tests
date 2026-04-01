using FluentAssertions;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using Xunit;

namespace TaskManager.Tests.Unit.Domain;

[Trait("Category", "Unit")]
[Trait("Feature", "Domain")]
public class TaskItemTests
{
    private readonly Guid _projetoId = Guid.NewGuid();

    [Fact]
    public void Criar_TituloValido_CriaComStatusPendente()
    {
        var task = TaskItem.Criar("Implementar login", _projetoId);

        task.Id.Should().NotBe(Guid.Empty);
        task.Titulo.Should().Be("Implementar login");
        task.Status.Should().Be(TaskItemStatus.Pendente);
        task.CriadoEm.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        task.ConcluidoEm.Should().BeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Criar_TituloInvalido_LancaArgumentException(string? titulo)
    {
        Action act = () => TaskItem.Criar(titulo!, _projetoId);
        act.Should().Throw<ArgumentException>().And.ParamName.Should().Be("titulo");
    }

    [Fact]
    public void Criar_ProjetoIdVazio_LancaArgumentException()
    {
        Action act = () => TaskItem.Criar("Título válido", Guid.Empty);
        act.Should().Throw<ArgumentException>().And.ParamName.Should().Be("projetoId");
    }

    [Fact]
    public void Completar_TaskPendente_MudaStatusParaConcluida()
    {
        var task = TaskItem.Criar("Tarefa", _projetoId);

        task.Completar();

        task.Status.Should().Be(TaskItemStatus.Concluida);
        task.ConcluidoEm.Should().NotBeNull();
        task.ConcluidoEm.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Completar_TaskJaConcluida_LancaInvalidOperationException()
    {
        var task = TaskItem.Criar("Tarefa", _projetoId);
        task.Completar();

        Action act = () => task.Completar();

        act.Should().Throw<InvalidOperationException>()
           .WithMessage("*já concluída*");
    }

    [Fact]
    public void Cancelar_TaskPendente_MudaStatusParaCancelada()
    {
        var task = TaskItem.Criar("Tarefa", _projetoId);

        task.Cancelar();

        task.Status.Should().Be(TaskItemStatus.Cancelada);
    }

    [Fact]
    public void Completar_TaskCancelada_LancaInvalidOperationException()
    {
        var task = TaskItem.Criar("Tarefa", _projetoId);
        task.Cancelar();

        Action act = () => task.Completar();

        act.Should().Throw<InvalidOperationException>()
           .WithMessage("*cancelada*");
    }
}

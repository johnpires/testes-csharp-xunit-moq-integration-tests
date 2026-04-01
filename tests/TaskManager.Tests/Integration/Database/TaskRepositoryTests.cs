using FluentAssertions;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Data.Repositories;
using TaskManager.Tests.Fixtures;
using Xunit;

namespace TaskManager.Tests.Integration.Database;

[Collection("Database")]
[Trait("Category", "Integration")]
public class TaskRepositoryTests
{
    private readonly TaskRepository _repo;

    public TaskRepositoryTests(DatabaseFixture fixture)
    {
        _repo = new TaskRepository(fixture.Context);
    }

    [Fact]
    public async Task AddAsync_TaskValida_SalvaCorretamente()
    {
        var task = TaskItem.Criar("Tarefa de integração", Guid.NewGuid());

        await _repo.AddAsync(task);

        var salva = await _repo.BuscarPorIdAsync(task.Id);
        salva.Should().NotBeNull();
        salva!.Titulo.Should().Be("Tarefa de integração");
    }

    [Fact]
    public async Task BuscarPorProjeto_ComMultiplasTarefas_RetornaApenasDoProjetoCorreto()
    {
        var projetoId = Guid.NewGuid();
        var t1 = TaskItem.Criar("T1", projetoId);
        var t2 = TaskItem.Criar("T2", projetoId);
        var tOutro = TaskItem.Criar("T3", Guid.NewGuid());

        await _repo.AddAsync(t1);
        await _repo.AddAsync(t2);
        await _repo.AddAsync(tOutro);

        var resultado = await _repo.BuscarPorProjetoAsync(projetoId);

        resultado.Should().HaveCountGreaterThanOrEqualTo(2);
        resultado.Should().AllSatisfy(t => t.ProjetoId.Should().Be(projetoId));
    }
}

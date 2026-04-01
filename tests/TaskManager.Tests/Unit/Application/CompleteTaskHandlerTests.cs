using FluentAssertions;
using Moq;
using TaskManager.Application.UseCases.CompleteTask;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using Xunit;

namespace TaskManager.Tests.Unit.Application;

[Trait("Category", "Unit")]
[Trait("Feature", "CompleteTask")]
public class CompleteTaskHandlerTests
{
    private readonly Mock<ITaskRepository> _mockRepo;
    private readonly Mock<INotificationService> _mockNotif;
    private readonly CompleteTaskHandler _handler;

    public CompleteTaskHandlerTests()
    {
        _mockRepo = new Mock<ITaskRepository>();
        _mockNotif = new Mock<INotificationService>();
        _handler = new CompleteTaskHandler(_mockRepo.Object, _mockNotif.Object);
    }

    [Fact]
    public async Task Handle_TaskExistente_CompletaENotifica()
    {
        var task = TaskItem.Criar("Tarefa pendente", Guid.NewGuid());
        _mockRepo.Setup(r => r.BuscarPorIdAsync(task.Id, default)).ReturnsAsync(task);

        await _handler.Handle(new CompleteTaskCommand(task.Id));

        _mockRepo.Verify(r => r.UpdateAsync(It.Is<TaskItem>(t => t.Id == task.Id), default), Times.Once);
        _mockNotif.Verify(n => n.NotificarConclusaoAsync(It.IsAny<TaskItem>(), default), Times.Once);
    }

    [Fact]
    public async Task Handle_TaskInexistente_LancaKeyNotFoundException()
    {
        _mockRepo.Setup(r => r.BuscarPorIdAsync(It.IsAny<Guid>(), default))
                 .ReturnsAsync((TaskItem?)null);

        Func<Task> act = () => _handler.Handle(new CompleteTaskCommand(Guid.NewGuid()));

        await act.Should().ThrowAsync<KeyNotFoundException>()
                 .WithMessage("*não encontrada*");
    }
}

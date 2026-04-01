using FluentAssertions;
using Moq;
using TaskManager.Application.UseCases.CreateTask;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using Xunit;

namespace TaskManager.Tests.Unit.Application;

[Trait("Category", "Unit")]
[Trait("Feature", "CreateTask")]
public class CreateTaskHandlerTests
{
    private readonly Mock<ITaskRepository> _mockRepo;
    private readonly Mock<INotificationService> _mockNotif;
    private readonly CreateTaskHandler _handler;

    public CreateTaskHandlerTests()
    {
        _mockRepo = new Mock<ITaskRepository>();
        _mockNotif = new Mock<INotificationService>();
        _handler = new CreateTaskHandler(_mockRepo.Object, _mockNotif.Object);
    }

    [Fact]
    public async Task Handle_ComandoValido_CriaTaskESalvaENotifica()
    {
        var command = new CreateTaskCommand("Nova tarefa", Guid.NewGuid());

        var resultado = await _handler.Handle(command);

        resultado.Should().NotBeNull();
        resultado.Titulo.Should().Be("Nova tarefa");
        _mockRepo.Verify(r => r.AddAsync(It.IsAny<TaskItem>(), default), Times.Once);
        _mockNotif.Verify(n => n.NotificarCriacaoAsync(It.IsAny<TaskItem>(), default), Times.Once);
    }

    [Fact]
    public async Task Handle_ComandoNulo_LancaArgumentNullException()
    {
        Func<Task> act = () => _handler.Handle(null!);
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task Handle_RepositorioFalha_PropagaExcecao()
    {
        _mockRepo.Setup(r => r.AddAsync(It.IsAny<TaskItem>(), default))
                 .ThrowsAsync(new InvalidOperationException("Banco offline"));

        var command = new CreateTaskCommand("Tarefa", Guid.NewGuid());
        Func<Task> act = () => _handler.Handle(command);

        await act.Should().ThrowAsync<InvalidOperationException>()
                 .WithMessage("Banco offline");

        // Notificação não deve ser enviada se repositório falhar
        _mockNotif.Verify(n => n.NotificarCriacaoAsync(It.IsAny<TaskItem>(), default), Times.Never);
    }
}

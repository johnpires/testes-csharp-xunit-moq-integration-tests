using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.UseCases.CompleteTask;
using TaskManager.Application.UseCases.CreateTask;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController(
    CreateTaskHandler createHandler,
    CompleteTaskHandler completeHandler,
    ITaskRepository repo) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var task = await repo.BuscarPorIdAsync(id);
        if (task is null) return NotFound();
        return Ok(task);
    }

    [HttpGet("projeto/{projetoId:guid}")]
    public async Task<IActionResult> GetByProjeto(Guid projetoId)
    {
        var tasks = await repo.BuscarPorProjetoAsync(projetoId);
        return Ok(tasks);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskCommand command)
    {
        var task = await createHandler.Handle(command);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpPatch("{id:guid}/completar")]
    public async Task<IActionResult> Complete(Guid id)
    {
        await completeHandler.Handle(new CompleteTaskCommand(id));
        return NoContent();
    }
}

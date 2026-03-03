using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using System;
using System.Threading;
using System.Threading.Tasks;
using TaskManager.Api.Controllers;
using TaskManager.Api.Dtos;
using TaskManager.Api.Models;
using TaskManager.Api.Services;

namespace TaskManager.Api.Tests;

[TestFixture]
public class TasksControllerTests
{
    [Test]
    public async Task GetById_ShouldReturn404_WhenMissing()
    {
        var svc = new Mock<ITasksService>();
        svc.Setup(s => s.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskResponse?)null);

        var controller = new TasksController(svc.Object);

        var result = await controller.GetById(Guid.NewGuid(), CancellationToken.None);

        result.Result.Should().BeOfType<NotFoundResult>();
    }

    [Test]
    public async Task Create_ShouldReturn201_WithLocation()
    {
        var id = Guid.NewGuid();
        var response = new TaskResponse
        {
            Id = id,
            Title = "t",
            Status = CoreTaskStatus.Todo,
            DueAtUtc = DateTime.UtcNow.AddDays(1),
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        var svc = new Mock<ITasksService>();
        svc.Setup(s => s.CreateAsync(It.IsAny<CreateTaskRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var controller = new TasksController(svc.Object);

        var result = await controller.Create(new CreateTaskRequest { Title = "t", DueAtUtc = DateTime.UtcNow.AddDays(1) }, CancellationToken.None);

        var created = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.ActionName.Should().Be(nameof(TasksController.GetById));
        ((TaskResponse)created.Value!).Id.Should().Be(id);
    }
}

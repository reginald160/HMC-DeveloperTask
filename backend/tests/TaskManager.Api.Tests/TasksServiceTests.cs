using FluentAssertions;
using NUnit.Framework;
using System;
using System.Linq;
using System.Threading.Tasks;
using TaskManager.Api.Dtos;
using TaskManager.Api.Models;
using TaskManager.Api.Services;

namespace TaskManager.Api.Tests;

[TestFixture]
public class TasksServiceTests
{
    [Test]
    public async Task CreateAsync_ShouldCreateTask_AndReturnResponse()
    {
        using var db = TestDbFactory.CreateContext(nameof(CreateAsync_ShouldCreateTask_AndReturnResponse));
        var sut = new TasksService(db);

        var due = DateTime.UtcNow.AddDays(2);
        var result = await sut.CreateAsync(new CreateTaskRequest
        {
            Title = "  Test title ",
            Description = "  desc ",
            Status = Models.CoreTaskStatus.Todo,
            DueAtUtc = due
        });

        result.Id.Should().NotBeEmpty();
        result.Title.Should().Be("Test title");
        result.Description.Should().Be("desc");
        result.Status.Should().Be(Models.CoreTaskStatus.Todo);
        result.DueAtUtc.Should().Be(due);

        var fromDb = await db.Tasks.FindAsync(result.Id);
        fromDb.Should().NotBeNull();
        fromDb!.Title.Should().Be("Test title");
    }

    [Test]
    public void CreateAsync_ShouldThrow_WhenDueAtMissing()
    {
        using var db = TestDbFactory.CreateContext(nameof(CreateAsync_ShouldThrow_WhenDueAtMissing));
        var sut = new TasksService(db);

        Func<Task> act = () => sut.CreateAsync(new CreateTaskRequest
        {
            Title = "title",
            DueAtUtc = null
        });

        act.Should().ThrowAsync<DomainValidationException>()
            .WithMessage("Validation failed");
    }

    [Test]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
    {
        using var db = TestDbFactory.CreateContext(nameof(GetByIdAsync_ShouldReturnNull_WhenNotFound));
        var sut = new TasksService(db);

        var result = await sut.GetByIdAsync(Guid.NewGuid());
        result.Should().BeNull();
    }

    [Test]
    public async Task UpdateAsync_ShouldUpdateExistingTask()
    {
        using var db = TestDbFactory.CreateContext(nameof(UpdateAsync_ShouldUpdateExistingTask));
        var sut = new TasksService(db);

        var created = await sut.CreateAsync(new CreateTaskRequest
        {
            Title = "t1",
            Description = null,
            Status = CoreTaskStatus.Todo,
            DueAtUtc = DateTime.UtcNow.AddDays(1)
        });

        var updated = await sut.UpdateAsync(created.Id, new UpdateTaskRequest
        {
            Title = "t2",
            Description = "d",
            Status = CoreTaskStatus.InProgress,
            DueAtUtc = DateTime.UtcNow.AddDays(3)
        });

        updated.Should().NotBeNull();
        updated!.Title.Should().Be("t2");
        updated.Description.Should().Be("d");
        updated.Status.Should().Be(CoreTaskStatus.InProgress);

        var fromDb = await db.Tasks.FindAsync(created.Id);
        fromDb!.Title.Should().Be("t2");
        fromDb.Status.Should().Be(CoreTaskStatus.InProgress);
    }

    [Test]
    public async Task UpdateStatusAsync_ShouldOnlyChangeStatus()
    {
        using var db = TestDbFactory.CreateContext(nameof(UpdateStatusAsync_ShouldOnlyChangeStatus));
        var sut = new TasksService(db);

        var due = DateTime.UtcNow.AddDays(1);
        var created = await sut.CreateAsync(new CreateTaskRequest
        {
            Title = "t1",
            Description = "d1",
            Status = CoreTaskStatus.Todo,
            DueAtUtc = due
        });

        var updated = await sut.UpdateStatusAsync(created.Id, new UpdateCoreTaskStatusRequest
        {
            Status = CoreTaskStatus.Done
        });

        updated!.Status.Should().Be(CoreTaskStatus.Done);
        updated.Title.Should().Be("t1");
        updated.Description.Should().Be("d1");
        updated.DueAtUtc.Should().Be(due);
    }

    [Test]
    public async Task DeleteAsync_ShouldRemoveTask()
    {
        using var db = TestDbFactory.CreateContext(nameof(DeleteAsync_ShouldRemoveTask));
        var sut = new TasksService(db);

        var created = await sut.CreateAsync(new CreateTaskRequest
        {
            Title = "t",
            DueAtUtc = DateTime.UtcNow.AddDays(1)
        });

        var deleted = await sut.DeleteAsync(created.Id);
        deleted.Should().BeTrue();

        var exists = await db.Tasks.FindAsync(created.Id);
        exists.Should().BeNull();
    }

    [Test]
    public async Task GetAllAsync_ShouldReturnInDueDateOrder()
    {
        using var db = TestDbFactory.CreateContext(nameof(GetAllAsync_ShouldReturnInDueDateOrder));
        var sut = new TasksService(db);

        var t2 = await sut.CreateAsync(new CreateTaskRequest { Title = "t2", DueAtUtc = DateTime.UtcNow.AddDays(2) });
        var t1 = await sut.CreateAsync(new CreateTaskRequest { Title = "t1", DueAtUtc = DateTime.UtcNow.AddDays(1) });

        var all = await sut.GetAllAsync();

        all.Select(x => x.Id).Should().ContainInOrder(t1.Id, t2.Id);
    }
}

using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;

namespace TaskManager.Api.Tests;

public static class TestDbFactory
{
    public static TasksDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<TasksDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new TasksDbContext(options);
    }
}

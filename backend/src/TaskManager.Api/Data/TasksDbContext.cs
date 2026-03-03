using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Models;

namespace TaskManager.Api.Data;

public class TasksDbContext : DbContext
{
    public TasksDbContext(DbContextOptions<TasksDbContext> options) : base(options) { }

    public DbSet<TaskItem> Tasks=> Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var task = modelBuilder.Entity<TaskItem>();

        task.HasKey(t => t.Id);
        task.Property(t => t.Title).IsRequired().HasMaxLength(200);
        task.Property(t => t.Description).HasMaxLength(2000);
        task.Property(t => t.Status).IsRequired();
        task.Property(t => t.DueAtUtc).IsRequired();
        task.Property(t => t.CreatedAtUtc).IsRequired();
        task.Property(t => t.UpdatedAtUtc).IsRequired();

        task.HasIndex(t => t.DueAtUtc);
        task.HasIndex(t => t.Status);

        base.OnModelCreating(modelBuilder);
    }
}

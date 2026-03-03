using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.Dtos;
using TaskManager.Api.Models;

namespace TaskManager.Api.Services;

public class TasksService : ITasksService
{
    private readonly TasksDbContext _db;

    public TasksService(TasksDbContext db)
    {
        _db = db;
    }

    public async Task<TaskResponse> CreateAsync(CreateTaskRequest request, CancellationToken ct = default)
    {
        ValidateDueAtUtc(request.DueAtUtc);

        var entity = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            Status = request.Status,
            DueAtUtc = request.DueAtUtc!.Value,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        _db.Tasks.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task<TaskResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);
        return entity is null ? null : Map(entity);
    }

    public async Task<IReadOnlyList<TaskResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var entities = await _db.Tasks.AsNoTracking()
            .OrderBy(t => t.DueAtUtc)
            .ThenBy(t => t.CreatedAtUtc)
            .ToListAsync(ct);

        return entities.Select(Map).ToList();
    }

    public async Task<TaskResponse?> UpdateAsync(Guid id, UpdateTaskRequest request, CancellationToken ct = default)
    {
        ValidateDueAtUtc(request.DueAtUtc);

        var entity = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (entity is null) return null;

        entity.Title = request.Title.Trim();
        entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        entity.Status = request.Status;
        entity.DueAtUtc = request.DueAtUtc!.Value;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task<TaskResponse?> UpdateStatusAsync(Guid id, UpdateCoreTaskStatusRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (entity is null) return null;

        entity.Status = request.Status;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (entity is null) return false;

        _db.Tasks.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static TaskResponse Map(TaskItem t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        Status = t.Status,
        DueAtUtc = t.DueAtUtc,
        CreatedAtUtc = t.CreatedAtUtc,
        UpdatedAtUtc = t.UpdatedAtUtc
    };

    private static void ValidateDueAtUtc(DateTime? dueAtUtc)
    {
        if (dueAtUtc is null)
        {
            throw new DomainValidationException(
                "Validation failed",
                new Dictionary<string, string[]> { ["dueAtUtc"] = new[] { "DueAtUtc is required." } }
            );
        }

        // Basic sanity check: reject extremely old dates (likely client bug).
        if (dueAtUtc.Value < new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc))
        {
            throw new DomainValidationException(
                "Validation failed",
                new Dictionary<string, string[]> { ["dueAtUtc"] = new[] { "DueAtUtc must be a valid UTC date/time." } }
            );
        }

        // If date kind is Unspecified/Local, we still store as provided; but the API contract is UTC.
    }
}

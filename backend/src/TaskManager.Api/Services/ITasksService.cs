using TaskManager.Api.Dtos;

namespace TaskManager.Api.Services;

public interface ITasksService
{
    Task<TaskResponse> CreateAsync(CreateTaskRequest request, CancellationToken ct = default);
    Task<TaskResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<TaskResponse>> GetAllAsync(CancellationToken ct = default);
    Task<TaskResponse?> UpdateAsync(Guid id, UpdateTaskRequest request, CancellationToken ct = default);
    Task<TaskResponse?> UpdateStatusAsync(Guid id, UpdateCoreTaskStatusRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}

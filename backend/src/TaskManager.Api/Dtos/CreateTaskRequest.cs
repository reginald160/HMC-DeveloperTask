using System.ComponentModel.DataAnnotations;
using TaskManager.Api.Models;

namespace TaskManager.Api.Dtos;

public class CreateTaskRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public Models.CoreTaskStatus Status { get; set; } = Models.CoreTaskStatus.Todo;

    /// <summary>
    /// Due date/time in UTC.
    /// </summary>
    [Required]
    public DateTime? DueAtUtc { get; set; }
}

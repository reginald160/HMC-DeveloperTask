using System.ComponentModel.DataAnnotations;
using TaskManager.Api.Models;

namespace TaskManager.Api.Dtos;

public class UpdateCoreTaskStatusRequest
{
    [Required]
    public CoreTaskStatus Status { get; set; }
}

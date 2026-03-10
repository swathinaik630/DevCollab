using System.ComponentModel.DataAnnotations;

namespace DevCollab.Application.DTOs;

public class CreateProjectDto
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;
}
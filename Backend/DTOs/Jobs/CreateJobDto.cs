using System.ComponentModel.DataAnnotations;

namespace Job_Portal.DTOs;

public class CreateJobDto
{
    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string Location { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int Salary { get; set; }

    [Required]
    public string JobType { get; set; } = string.Empty;
}

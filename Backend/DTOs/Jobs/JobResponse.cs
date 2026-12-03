namespace Job_Portal.DTOs;

public class JobResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int Salary { get; set; }
    public string JobType { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int RecruiterId { get; set; }
    public DateTime CreatedAt { get; set; }
}

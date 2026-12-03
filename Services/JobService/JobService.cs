using Microsoft.EntityFrameworkCore;
using Job_Portal.Backend.Models;
using Job_Portal.Data;
using Job_Portal.DTOs;

namespace Job_Portal.Service;

public class JobService : IJobService
{
    private readonly ApplicationDbContext _context;

    public JobService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<JobResponse>> GetAllJobsAsync()
    {
        var jobs = await _context.Jobs
            .AsNoTracking()
            .Where(x => x.IsActive)
            .ToListAsync();

        return jobs.Select(MapToResponse).ToList();
    }

    public async Task<JobResponse?> GetJobByIdAsync(int id)
    {
        var job = await _context.Jobs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return job is null ? null : MapToResponse(job);
    }

    public async Task<JobResponse> CreateJobAsync(CreateJobDto jobDto, int recruiterId)
    {
        var newJob = new Job
        {
            Title = jobDto.Title,
            Description = jobDto.Description,
            Location = jobDto.Location,
            Salary = jobDto.Salary,
            JobType = jobDto.JobType,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            RecruiterId = recruiterId
        };

        _context.Jobs.Add(newJob);
        await _context.SaveChangesAsync();

        return MapToResponse(newJob);
    }

    private static JobResponse MapToResponse(Job job) => new()
    {
        Id = job.Id,
        Title = job.Title,
        Description = job.Description,
        Location = job.Location,
        Salary = job.Salary,
        JobType = job.JobType,
        IsActive = job.IsActive,
        RecruiterId = job.RecruiterId,
        CreatedAt = job.CreatedAt
    };
}

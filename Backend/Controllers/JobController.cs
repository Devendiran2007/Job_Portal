using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Job_Portal.DTOs;
using Job_Portal.Service;

[ApiController]
[Route("api/jobs")]
public class JobController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobController(IJobService jobService)
    {
        _jobService = jobService;
    }

    private int? CurrentUserId()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userId, out var id) ? id : null;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllJobs()
    {
        var jobs = await _jobService.GetAllJobsAsync();
        return Ok(jobs);
    }

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<IActionResult> GetJobById(int id)
    {
        var job = await _jobService.GetJobByIdAsync(id);
        if (job is null)
        {
            return NotFound("No job exists with the given ID.");
        }

        return Ok(job);
    }

    [HttpPost]
    [Authorize(Roles = "Recruiter")]
    public async Task<IActionResult> CreateJob([FromBody] CreateJobDto jobDto)
    {
        var recruiterId = CurrentUserId();
        if (recruiterId is null)
        {
            return Unauthorized();
        }

        var createdJob = await _jobService.CreateJobAsync(jobDto, recruiterId.Value);
        
        return CreatedAtAction(nameof(GetJobById), new { id = createdJob.Id }, createdJob);
    }
}

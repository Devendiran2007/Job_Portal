using Job_Portal.DTOs;

namespace Job_Portal.Service;

public interface IJobService
{
    Task<List<JobResponse>> GetAllJobsAsync();

    Task<JobResponse?> GetJobByIdAsync(int id);

    Task<JobResponse> CreateJobAsync(CreateJobDto jobDto, int recruiterId);
}

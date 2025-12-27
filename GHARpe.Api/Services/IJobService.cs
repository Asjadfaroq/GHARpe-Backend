using GHARpe.Shared.DTOs;
using GHARpe.Shared.Models;

namespace GHARpe.Api.Services;

public interface IJobService
{
    Task<JobListingResponseDto> GetJobsAsync(JobFilterDto filter);
    Task<JobDetailDto?> GetJobByIdAsync(int jobId);
    Task<Job> CreateJobAsync(CreateJobDto createJobDto);
    Task<Job?> UpdateJobAsync(int jobId, UpdateJobDto updateJobDto);
    Task<bool> DeleteJobAsync(int jobId);
    Task<List<JobStatusDto>> GetJobStatusesAsync();
    Task<List<CategoryOptionDto>> GetCategoriesAsync();

}
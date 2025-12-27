using Microsoft.AspNetCore.Mvc;
using GHARpe.Api.Services;
using GHARpe.Shared.DTOs;
using GHARpe.Api.Attributes;

namespace GHARpe.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class JobController : ControllerBase
{
    private readonly IJobService _jobService;
    private readonly ILogger<JobController> _logger;

    public JobController(IJobService jobService, ILogger<JobController> logger)
    {
        _jobService = jobService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<JobListingResponseDto>> GetJobs([FromQuery] JobFilterDto filter)
    {
        try
        {
            var result = await _jobService.GetJobsAsync(filter);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting jobs with filter: {@Filter}", filter);
            return StatusCode(500, "An error occurred while retrieving jobs");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<JobDetailDto>> GetJob(int id)
    {
        try
        {
            var job = await _jobService.GetJobByIdAsync(id);
            if (job == null)
            {
                return NotFound($"Job with ID {id} not found");
            }
            return Ok(job);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting job with ID: {JobId}", id);
            return StatusCode(500, "An error occurred while retrieving the job");
        }
    }

    [HttpPost]
    public async Task<ActionResult<JobDetailDto>> CreateJob([FromBody] CreateJobDto createJobDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var job = await _jobService.CreateJobAsync(createJobDto);
            var jobDetail = await _jobService.GetJobByIdAsync(job.JobId);
            
            return CreatedAtAction(nameof(GetJob), new { id = job.JobId }, jobDetail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating job: {@CreateJobDto}", createJobDto);
            return StatusCode(500, "An error occurred while creating the job");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<JobDetailDto>> UpdateJob(int id, [FromBody] UpdateJobDto updateJobDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var job = await _jobService.UpdateJobAsync(id, updateJobDto);
            if (job == null)
            {
                return NotFound($"Job with ID {id} not found");
            }

            var jobDetail = await _jobService.GetJobByIdAsync(id);
            return Ok(jobDetail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating job with ID {JobId}: {@UpdateJobDto}", id, updateJobDto);
            return StatusCode(500, "An error occurred while updating the job");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteJob(int id)
    {
        try
        {
            var result = await _jobService.DeleteJobAsync(id);
            if (!result)
            {
                return NotFound($"Job with ID {id} not found");
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting job with ID: {JobId}", id);
            return StatusCode(500, "An error occurred while deleting the job");
        }
    }

    [HttpGet("statuses")]
    public async Task<ActionResult<List<JobStatusDto>>> GetJobStatuses()
    {
        try
        {
            var statuses = await _jobService.GetJobStatusesAsync();
            return Ok(statuses);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting job statuses");
            return StatusCode(500, "An error occurred while retrieving job statuses");
        }
    }

    [HttpGet("categories")]
    public async Task<ActionResult<List<CategoryOptionDto>>> GetCategories()
    {
        try
        {
            var categories = await _jobService.GetCategoriesAsync();
            return Ok(categories);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting categories");
            return StatusCode(500, "An error occurred while retrieving categories");
        }
    }


}
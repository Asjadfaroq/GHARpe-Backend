using Microsoft.EntityFrameworkCore;
using GHARpe.Api.Data;
using GHARpe.Shared.DTOs;
using GHARpe.Shared.Models;

namespace GHARpe.Api.Services;

public class JobService : IJobService
{
    private readonly JobDbContext _context;

    public JobService(JobDbContext context)
    {
        _context = context;
    }

    public async Task<JobListingResponseDto> GetJobsAsync(JobFilterDto filter)
    {
        var query = _context.Jobs
            .Include(j => j.Category)
            .Include(j => j.Poster)
            .Include(j => j.Quotes)
            .AsQueryable();

        // Apply filters
        if (filter.DateFrom.HasValue)
        {
            query = query.Where(j => j.PostedDate >= filter.DateFrom.Value);
        }

        if (filter.DateTo.HasValue)
        {
            query = query.Where(j => j.PostedDate <= filter.DateTo.Value);
        }



        if (!string.IsNullOrEmpty(filter.Categories))
        {
            var categories = filter.Categories.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(c => c.Trim().ToLower()).ToList();
            query = query.Where(j => categories.Contains(j.Category.Name.ToLower()));
        }

        if (!string.IsNullOrEmpty(filter.Status))
        {
            query = query.Where(j => j.Status == filter.Status);
        }

        if (!string.IsNullOrEmpty(filter.Search))
        {
            var searchTerm = filter.Search.ToLower();
            query = query.Where(j => 
                j.Title.ToLower().Contains(searchTerm) ||
                j.Category.Name.ToLower().Contains(searchTerm) ||
                j.Poster.FullName.ToLower().Contains(searchTerm) ||
                j.City.ToLower().Contains(searchTerm) ||
                j.Status.ToLower().Contains(searchTerm));
        }

        // Get total count before pagination
        var totalCount = await query.CountAsync();

        // Apply pagination
        var jobs = await query
            .OrderByDescending(j => j.PostedDate)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(j => new JobListingDto
            {
                JobId = j.JobId,
                Title = j.Title,
                Category = j.Category.Name,
                Poster = j.Poster.FullName,
                PostedDate = j.PostedDate,
                QuotesCount = j.Quotes.Count(),
                City = j.City,
                Status = j.Status,
                ImageUrl = j.ImageUrl,

            })
            .ToListAsync();

        var totalPages = (int)Math.Ceiling((double)totalCount / filter.PageSize);

        return new JobListingResponseDto
        {
            Jobs = jobs,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalPages = totalPages,
            HasNextPage = filter.Page < totalPages,
            HasPreviousPage = filter.Page > 1
        };
    }

    public async Task<JobDetailDto?> GetJobByIdAsync(int jobId)
    {
        var job = await _context.Jobs
            .Include(j => j.Category)
            .Include(j => j.Poster)
            .Include(j => j.Quotes)
                .ThenInclude(q => q.SubmittedBy)
            .Include(j => j.Leads)
                .ThenInclude(l => l.User)
            .FirstOrDefaultAsync(j => j.JobId == jobId);

        if (job == null)
            return null;

        return new JobDetailDto
        {
            JobId = job.JobId,
            Title = job.Title,
            Description = job.Description ?? string.Empty,
            Status = job.Status,
            PostedDate = job.PostedDate,
            Address = job.Address,
            PhoneNumber = job.PhoneNumber,
            Notes = job.Notes,
            Measurements = job.Measurements,
            Deadline = job.Deadline,
            City = job.City,

            ImageUrl = job.ImageUrl,
            Category = new CategoryDetailDto
            {
                CategoryId = job.Category.CategoryId,
                Name = job.Category.Name,
                ThumbnailUrl = job.Category.ThumbnailUrl
            },
            Poster = new UserDetailDto
            {
                Id = job.Poster.Id,
                FullName = job.Poster.FullName,
                Email = job.Poster.Email,
                AvatarUrl = job.Poster.AvatarUrl
            },
            Quotes = job.Quotes.Select(q => new QuoteDto
            {
                QuoteId = q.QuoteId,
                DateSubmitted = q.DateSubmitted,
                SubmittedBy = q.SubmittedBy.FullName,
                Amount = q.Amount,
                Status = q.Status,
                Notes = q.Notes
            }).OrderByDescending(q => q.DateSubmitted).ToList(),
            Leads = job.Leads.Where(l => l.IsActive).Select(l => new LeadDto
            {
                LeadId = l.LeadId,
                Email = l.Email,
                FullName = l.FullName,
                FavoritedAt = l.FavoritedAt
            }).OrderByDescending(l => l.FavoritedAt).ToList(),
            QuotesCount = job.Quotes.Count,
            LeadsCount = job.Leads.Count(l => l.IsActive)
        };
    }

    public async Task<Job> CreateJobAsync(CreateJobDto createJobDto)
    {
        var job = new Job
        {
            Title = createJobDto.Title,
            CategoryId = createJobDto.CategoryId,
            PosterId = createJobDto.PosterId,
            City = createJobDto.City,

            Description = createJobDto.Description,
            ImageUrl = createJobDto.ImageUrl,
            PostedDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            Status = JobListingStatus.PendingApproval
        };

        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();
        return job;
    }

    public async Task<Job?> UpdateJobAsync(int jobId, UpdateJobDto updateJobDto)
    {
        var job = await _context.Jobs.FindAsync(jobId);
        if (job == null)
            return null;

        job.Title = updateJobDto.Title;
        job.CategoryId = updateJobDto.CategoryId;
        job.City = updateJobDto.City;

        job.Description = updateJobDto.Description;
        job.ImageUrl = updateJobDto.ImageUrl;
        job.Status = updateJobDto.Status;
        job.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return job;
    }

    public async Task<bool> DeleteJobAsync(int jobId)
    {
        var job = await _context.Jobs.FindAsync(jobId);
        if (job == null)
            return false;

        _context.Jobs.Remove(job);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<JobStatusDto>> GetJobStatusesAsync()
    {
        return JobListingStatus.AllStatuses.Select(status => new JobStatusDto
        {
            Status = status,
            DisplayName = status
        }).ToList();
    }

    public async Task<List<CategoryOptionDto>> GetCategoriesAsync()
    {
        return await _context.Categories
            .Where(c => c.IsActive)
            .Select(c => new CategoryOptionDto
            {
                CategoryId = c.CategoryId,
                Name = c.Name,
                ParentCategoryId = c.ParentCategoryId
            })
            .OrderBy(c => c.Name)
            .ToListAsync();
    }


}
using Microsoft.EntityFrameworkCore;
using GHARpe.Api.Data;
using GHARpe.Shared.DTOs;
using GHARpe.Shared.Models;

namespace GHARpe.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly JobDbContext _context;

    public CategoryService(JobDbContext context)
    {
        _context = context;
    }

    public async Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request)
    {
        var category = new Category
        {
            Name = request.Name,
            ParentCategoryId = request.ParentCategoryId,
            IsActive = request.IsActive,
            CreatedDate = DateTime.UtcNow
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return await GetCategoryAsync(category.CategoryId) ?? throw new InvalidOperationException("Failed to create category");
    }

    public async Task<CategoryResponse> UpdateCategoryAsync(UpdateCategoryRequest request)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.CategoryId == request.CategoryId);

        if (category == null)
            throw new InvalidOperationException("Category not found");

        // Prevent circular references
        if (request.ParentCategoryId == category.CategoryId)
            throw new InvalidOperationException("A category cannot be its own parent");

        // Check if the new parent is one of the category's descendants
        if (request.ParentCategoryId.HasValue)
        {
            var isDescendant = await IsDescendantAsync(category.CategoryId, request.ParentCategoryId.Value);
            if (isDescendant)
                throw new InvalidOperationException("Cannot set a descendant as the parent category");
        }

        category.Name = request.Name;
        category.ParentCategoryId = request.ParentCategoryId;
        category.IsActive = request.IsActive;
        category.UpdatedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetCategoryAsync(category.CategoryId) ?? throw new InvalidOperationException("Failed to update category");
    }

    public async Task DeleteCategoryAsync(int categoryId)
    {
        var category = await _context.Categories
            .Include(c => c.ChildCategories)
            .FirstOrDefaultAsync(c => c.CategoryId == categoryId);

        if (category == null)
            throw new ArgumentException("Category not found");

        // Check if the category has children
        if (category.ChildCategories.Any())
            throw new InvalidOperationException("Cannot delete a category with child categories. Please delete or reassign child categories first.");

        // Check if category is being used by any jobs
        var jobsUsingCategory = await _context.Jobs.AnyAsync(j => j.CategoryId == categoryId);
        if (jobsUsingCategory)
        {
            throw new InvalidOperationException($"Cannot delete category '{category.Name}' because it is being used by jobs. You can modify the category name or parent category, but deletion is not allowed.");
        }

        // Only delete if no jobs are associated and no child categories
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
    }

    public async Task<CategoryResponse?> GetCategoryAsync(int categoryId)
    {
        var category = await _context.Categories
            .Include(c => c.ParentCategory)
            .Include(c => c.ChildCategories)
            .FirstOrDefaultAsync(c => c.CategoryId == categoryId);

        if (category == null)
            return null;

        return MapToCategoryResponse(category);
    }

    public async Task<CategoryListResponse> GetCategoriesAsync()
    {
        // Only return normal categories (categories that have a parent)
        // Parent categories are not shown in the main listing
        var categories = await _context.Categories
            .Include(c => c.ParentCategory)
            .Include(c => c.ChildCategories)
            .Where(c => c.ParentCategoryId.HasValue) // Normal categories with parents
            .OrderBy(c => c.Name)
            .ToListAsync();

        var response = new CategoryListResponse
        {
            Categories = categories.Select(MapToCategoryResponse).ToList()
        };

        return response;
    }

    public async Task<CategoryListResponse> GetParentCategoriesAsync()
    {
        // Return only parent categories (categories without a parent)
        var parentCategories = await _context.Categories
            .Where(c => !c.ParentCategoryId.HasValue && c.IsActive) // Only top-level active categories
            .OrderBy(c => c.Name)
            .ToListAsync();

        var response = new CategoryListResponse
        {
            Categories = parentCategories.Select(MapToCategoryResponse).ToList()
        };

        return response;
    }

    private CategoryResponse MapToCategoryResponse(Category category)
    {
        return new CategoryResponse
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
            ParentCategoryId = category.ParentCategoryId,
            ParentCategoryName = category.ParentCategory?.Name,
            IsActive = category.IsActive,
            CreatedDate = category.CreatedDate,
            UpdatedDate = category.UpdatedDate,
            ChildCategories = category.ChildCategories
                .Select(c => new CategoryResponse
                {
                    CategoryId = c.CategoryId,
                    Name = c.Name,
                    ParentCategoryId = c.ParentCategoryId,
                    IsActive = c.IsActive,
                    CreatedDate = c.CreatedDate,
                    UpdatedDate = c.UpdatedDate
                })
                .ToList()
        };
    }

    private async Task<bool> IsDescendantAsync(int ancestorId, int potentialDescendantId)
    {
        var potentialDescendant = await _context.Categories.FindAsync(potentialDescendantId);
        if (potentialDescendant == null)
            return false;

        if (!potentialDescendant.ParentCategoryId.HasValue)
            return false;

        if (potentialDescendant.ParentCategoryId.Value == ancestorId)
            return true;

        return await IsDescendantAsync(ancestorId, potentialDescendant.ParentCategoryId.Value);
    }
}
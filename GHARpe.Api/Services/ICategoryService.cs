using GHARpe.Shared.DTOs;

namespace GHARpe.Api.Services;

public interface ICategoryService
{
    Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request);
    Task<CategoryResponse> UpdateCategoryAsync(UpdateCategoryRequest request);
    Task DeleteCategoryAsync(int categoryId);
    Task<CategoryResponse?> GetCategoryAsync(int categoryId);
    Task<CategoryListResponse> GetCategoriesAsync();
    Task<CategoryListResponse> GetParentCategoriesAsync();
}
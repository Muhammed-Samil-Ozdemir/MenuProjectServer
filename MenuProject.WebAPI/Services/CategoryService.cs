using MenuProject.WebAPI.Context;
using MenuProject.WebAPI.Dtos;
using MenuProject.WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace MenuProject.WebAPI.Services;

public sealed class CategoryService(AppDbContext dbContext)
{
    public async Task<List<CategoryDto>> GetAllAsync()
    {
        var categories = await dbContext.Categories.Select(c =>
            new CategoryDto(c.Id, c.Name)).ToListAsync();
        
        return categories;
    }
    
    public async Task<CategoryDto?> GetByIdAsync(Guid id)
    {
        var category = await dbContext.Categories.Where(f => f.Id == id).Select(f => 
                new CategoryDto(f.Id, f.Name)).FirstOrDefaultAsync();
        
        return category;
    }
    
    public async Task CreateAsync(CategoryCommandDto request)
    {
        var anyExists = await dbContext.Categories.AnyAsync(f => f.Name == request.Name);
        if (anyExists)
            throw new BadHttpRequestException("Category with the same name already exists!");
        
        var category = await dbContext.Categories.AddAsync(new Category()
        {
            Name = request.Name,
        });
        
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Guid id, CategoryCommandDto request)
    {
        var category = await dbContext.Categories.Where(f => f.Id == id).FirstOrDefaultAsync();
        
        category!.Name = request.Name;
        
        await dbContext.SaveChangesAsync();
    }
    
    public async Task DeleteAsync(Guid id)
    {
        var category = await dbContext.Categories.Where(f => f.Id == id).FirstOrDefaultAsync();
        if (category is not null)
        {
            dbContext.Categories.Remove(category);
            await dbContext.SaveChangesAsync();
        }
    }
}
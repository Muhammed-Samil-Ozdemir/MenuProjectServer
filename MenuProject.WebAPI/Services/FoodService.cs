using MenuProject.WebAPI.Context;
using MenuProject.WebAPI.Dtos;
using MenuProject.WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace MenuProject.WebAPI.Services;

public sealed class FoodService(AppDbContext dbContext)
{
    public async Task<List<FoodDto>> GetAllAsync()
    {
        var foods = await dbContext.Foods
            .Include(f => f.Category)
            .OrderBy(f => f.Category.Name)
            .Select(f => new FoodDto(
                f.Id,
                f.Name,
                f.Description,
                f.Price,
                f.ImageUrl,
                new CategoryDto(
                    f.Category.Id,
                    f.Category.Name)))
            .ToListAsync();

        return foods;
    }
    
    public async Task<FoodDto?> GetByIdAsync(Guid id)
    {
        var food = await dbContext.Foods.Include(f => f.Category)
            .Where(f => f.Id == id)
            .Select(f => new FoodDto(
                f.Id,
                f.Name,
                f.Description,
                f.Price,
                f.ImageUrl,
                new CategoryDto(
                    f.Category.Id,
                    f.Category.Name)))
            .FirstOrDefaultAsync();
        
        return food;
    }
    
    public async Task CreateAsync(FoodCommandDto request)
    {
        var food = await dbContext.Foods.AddAsync(new Food()
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            ImageUrl = request.ImageUrl,
            CategoryId = request.CategoryId
        });
        
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Guid id, FoodCommandDto request)
    {
        var food = await dbContext.Foods.Where(f => f.Id == id).FirstOrDefaultAsync();
        
        food!.Name = request.Name;
        food.Description = request.Description;
        food.Price = request.Price;
        food.ImageUrl = request.ImageUrl;
        food.CategoryId = request.CategoryId;
        
        await dbContext.SaveChangesAsync();
    }
    
    public async Task DeleteAsync(Guid id)
    {
        var food = await dbContext.Foods.Where(f => f.Id == id).FirstOrDefaultAsync();
        if (food is not null)
        {
            dbContext.Foods.Remove(food);
            await dbContext.SaveChangesAsync();
        }
    }
}
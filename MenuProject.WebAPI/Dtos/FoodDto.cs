namespace MenuProject.WebAPI.Dtos;

public sealed record FoodDto(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    string ImageUrl,
    CategoryDto Category);
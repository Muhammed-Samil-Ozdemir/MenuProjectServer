namespace MenuProject.WebAPI.Dtos;

public sealed record FoodCommandDto(
    string Name,
    string? Description,
    decimal Price,
    string ImageUrl,
    Guid CategoryId);
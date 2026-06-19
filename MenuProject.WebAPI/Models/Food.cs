using MenuProject.WebAPI.Abstractions;

namespace MenuProject.WebAPI.Models;

public sealed class Food : BaseEntity
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = default!;
    
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = default!;
}
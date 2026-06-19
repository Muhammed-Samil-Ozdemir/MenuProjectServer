using MenuProject.WebAPI.Abstractions;

namespace MenuProject.WebAPI.Models;

public sealed class Category : BaseEntity
{
    public string Name { get; set; } = default!;
    
    public List<Food> Foods { get; set; }
}
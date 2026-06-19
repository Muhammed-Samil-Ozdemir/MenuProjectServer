using MenuProject.WebAPI.Abstractions;

namespace MenuProject.WebAPI.Models;

public sealed class User : BaseEntity
{
    public string UserName { get; set; } = default!;
    public string Password { get; set; } = default!;
    
    public bool VerifyPassword(string password) => password == Password;
}
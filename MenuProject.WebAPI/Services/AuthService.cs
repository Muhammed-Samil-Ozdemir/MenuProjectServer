using MenuProject.WebAPI.Context;
using MenuProject.WebAPI.Dtos;
using MenuProject.WebAPI.Providers;
using Microsoft.EntityFrameworkCore;

namespace MenuProject.WebAPI.Services;

public class AuthService(AppDbContext dbContext, JwtProvider jwtProvider)
{
    public async Task<string> LoginAsync(LoginDto request)
    {
        var user = await dbContext.Users
            .Where(u => u.UserName == request.UserName)
            .FirstOrDefaultAsync();
        if (user is null)
            throw new BadHttpRequestException("Invalid email or password!");
        
        var checkPassword = user.VerifyPassword(request.Password);
        if (!checkPassword)
            throw new BadHttpRequestException("Invalid email or password!");
        
        var token = jwtProvider.CreateToken(user);
        
        return token;
    }
}
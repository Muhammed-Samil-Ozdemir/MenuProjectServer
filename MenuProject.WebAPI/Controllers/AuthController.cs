using MenuProject.WebAPI.Dtos;
using MenuProject.WebAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace MenuProject.WebAPI.Controllers;

[Route("auth")]
[ApiController]
public class AuthController(AuthService service) : ControllerBase
{
    [HttpPost]
    [Route("login")]
    public async Task<IActionResult> Login(LoginDto request)
    {
        var token = await service.LoginAsync(request);
        return Ok(new { token });
    }
}
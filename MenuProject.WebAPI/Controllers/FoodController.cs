using MenuProject.WebAPI.Dtos;
using MenuProject.WebAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenuProject.WebAPI.Controllers;

[Route("foods")]
[ApiController]
public class FoodController(FoodService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await service.GetAllAsync());
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id) =>
        Ok(await service.GetByIdAsync(id));

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(FoodCommandDto request)
    {
        await service.CreateAsync(request);
        return Ok();
    }
    
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Update(Guid id, FoodCommandDto request)
    {
        await service.UpdateAsync(id, request);
        return Ok();
    }
    
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        await service.DeleteAsync(id);
        return Ok();
    }
}

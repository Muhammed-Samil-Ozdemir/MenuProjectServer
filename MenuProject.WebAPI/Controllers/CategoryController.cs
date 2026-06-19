using MenuProject.WebAPI.Dtos;
using MenuProject.WebAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MenuProject.WebAPI.Controllers;

[Route("categories")]
[ApiController]
public class CategoryController(CategoryService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await service.GetAllAsync());
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id) =>
        Ok(await service.GetByIdAsync(id));

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(CategoryCommandDto request)
    {
        await service.CreateAsync(request);
        return Ok();
    }
    
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Update(Guid id, CategoryCommandDto request)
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
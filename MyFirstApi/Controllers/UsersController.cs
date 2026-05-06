using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyFirstApi.DTOs;
using MyFirstApi.Interfaces;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _repository;

    public UsersController(IUserRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers() => Ok(await _repository.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUser(string id)
    {
        var user = await _repository.GetByIdAsync(id);
        return user == null ? NotFound() : Ok(user);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateUser(RegisterDto dto)
    {
        var result = await _repository.CreateAsync(dto);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return Ok("User created");
    }

    [HttpPost("change-role")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ChangeRole(string userId, string newRole)
    {
        var success = await _repository.ChangeRoleAsync(userId, newRole);
        return success ? Ok("Role updated") : NotFound();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateUserDto dto)
    {
        var success = await _repository.UpdateAsync(id, dto);
        return success ? Ok("Updated") : NotFound();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string id)
    {
        var success = await _repository.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }
}

using Microsoft.AspNetCore.Mvc;
using MyFirstApi.DTOs;
using MyFirstApi.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthRepository _authRepo;

    public AuthController(IAuthRepository authRepo)
    {
        _authRepo = authRepo;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var result = await _authRepo.RegisterAsync(dto);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return Ok("Registered Successfully");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var result = await _authRepo.LoginAsync(dto);
        if (!result.Succeeded) return Unauthorized(result.Message);

        return Ok(new { result.Message, result.Roles });
    }
}

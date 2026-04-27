using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;
using MyFirstApi.Models;
using MyFirstApi.Services;
using MyFirstApi.DTOs;
namespace MyFirstApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserService _service;
        public UsersController(UserService service) => _service = service;
        
       
        [HttpPost("register")]
        public async Task<IActionResult> Register(UserDto dto)
        {
            var user = new User
            {
                UserName = dto.UserName,
                Address = dto.Address,
                Age = dto.Age
            };

            await _service.RegisterAsync(user, dto.Password);

            return Ok(new { message = "User registered successfully" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _service.LoginAsync(dto.UserName, dto.Password);
            // Usually, you would generate a JWT token here
            return Ok(new { user.UserName, user.Role });
        }

        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole(int userId, string role)
        {
            await _service.AssignRoleAsync(userId, role);
            return Ok("Role assigned successfully");
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAll()
        {
            var users = await _service.GetUsersAsync();
            if (users == null) return NotFound();
            return Ok(users); // 200 OK
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetById(int id)
        {
            var user = await _service.GetUserByIdAsync(id);

            if (user == null)
            {
                return NotFound(); 
            }

            return Ok(user);
        }

        [HttpPost("CreateUser")]
        public async Task<IActionResult> Create(User user)
        {
            await _service.CreateUserAsync(user);
            return Created();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, User user)
        {
            try
            {
                await _service.UpdateUserAsync(id, user);
                return Ok(new { message = "User updated successfully!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteUserAsync(id);
            return NoContent(); 
        }
    }
}


using Microsoft.AspNetCore.Identity;
using MyFirstApi.DTOs;
using MyFirstApi.Interfaces;
using MyFirstApi.Models;

namespace MyFirstApi.Repos
{
    public class AuthRepository : IAuthRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthRepository(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IdentityResult> RegisterAsync(RegisterDto dto)
        {
            var user = new ApplicationUser
            {
                UserName = dto.UserName,
                Email = dto.Email,
                Address = dto.Address,
                Age = dto.Age,
                PhoneNumber = dto.PhoneNumber,
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "User");
            }
            return result;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return new LoginResponseDto { Succeeded = false, Message = "Invalid credentials" };

            var result = await _signInManager.PasswordSignInAsync(user, dto.Password, isPersistent: true, lockoutOnFailure: false);

            if (!result.Succeeded)
                return new LoginResponseDto { Succeeded = false, Message = "Invalid credentials" };

            var roles = await _userManager.GetRolesAsync(user);
            return new LoginResponseDto
            {
                Succeeded = true,
                Message = "Logged in successfully",
                Roles = roles
            };
        }
    }

}

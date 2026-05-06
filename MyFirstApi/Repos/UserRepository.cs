using Microsoft.AspNetCore.Identity;
using MyFirstApi.DTOs;
using MyFirstApi.Interfaces;
using MyFirstApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MyFirstApi.Repos
{
    public class UserRepository : IUserRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context; // For optimized Join queries

        public UserRepository(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
        {
            // Optimized Join: N+1 problem fix (saare users aur roles aik hi baar mein)
            return await (from user in _context.Users
                          join userRole in _context.UserRoles on user.Id equals userRole.UserId into ur
                          from subUserRole in ur.DefaultIfEmpty()
                          join role in _context.Roles on subUserRole.RoleId equals role.Id into r
                          from subRole in r.DefaultIfEmpty()
                          select new UserResponseDto
                          {
                              Id = user.Id,
                              UserName = user.UserName,
                              Email = user.Email,
                              Address = user.Address,
                              PhoneNumber = user.PhoneNumber,
                              Age = user.Age,
                              Role = subRole.Name
                          }).ToListAsync();
        }

        public async Task<UserResponseDto> GetByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return null;

            var roles = await _userManager.GetRolesAsync(user);
            return new UserResponseDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Address = user.Address,
                PhoneNumber = user.PhoneNumber,
                Age = user.Age,
                Role = roles.FirstOrDefault()
            };
        }

        public async Task<IdentityResult> CreateAsync(RegisterDto dto)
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
                await _userManager.AddToRoleAsync(user, dto.Role ?? "User");
            }

            return result; // Ab ye error nahi dega
        }


        public async Task<bool> ChangeRoleAsync(string userId, string newRole)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            var result = await _userManager.AddToRoleAsync(user, newRole);
            return result.Succeeded;
        }

        public async Task<bool> UpdateAsync(string id, UpdateUserDto dto)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return false;

            user.UserName = dto.UserName;
            user.Email = dto.Email;
            user.Address = dto.Address;
            user.PhoneNumber = dto.PhoneNumber;
            user.Age = dto.Age;

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, dto.Role);

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return false;

            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded;
        }
    }

}

using Microsoft.AspNetCore.Identity;
using MyFirstApi.DTOs;

namespace MyFirstApi.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<UserResponseDto>> GetAllAsync();
        Task<UserResponseDto> GetByIdAsync(string id);
        Task<IdentityResult> CreateAsync(RegisterDto dto);
        Task<bool> ChangeRoleAsync(string userId, string newRole);
        Task<bool> UpdateAsync(string id, UpdateUserDto dto);
        Task<bool> DeleteAsync(string id);
    }

}

using Microsoft.AspNetCore.Identity;
using MyFirstApi.DTOs;

namespace MyFirstApi.Interfaces
{
    public interface IAuthRepository
    {
        Task<IdentityResult> RegisterAsync(RegisterDto dto);
        Task<LoginResponseDto> LoginAsync(LoginDto dto);
    }
}

using JwtAuth.Dto;
using JwtAuth.Entities;

namespace JwtAuth.Services
{
    public interface IAuthService
    {
        Task<TokenResponseDto?> LoginAsync(UserDto request);
        Task<User?> RegisterAsync(UserDto request);
    }
}
using ASP.NET_imtahan_Project.DTO.Auth;
using ASP.NET_imtahan_Project.DTO.Users;

namespace ASP.NET_imtahan_Project.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);

    Task<AuthResponseDto> UpdateProfileAsync(string email, UpdateProfileDto dto);

    Task<bool> ChangePasswordAsync(string email, ChangePasswordDto dto);

    Task<bool> DeleteOwnProfileAsync(Guid userId);

    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto);
}

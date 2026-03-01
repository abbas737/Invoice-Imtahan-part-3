using ASP.NET_imtahan_Project.Common;
using ASP.NET_imtahan_Project.DTO.Auth;
using ASP.NET_imtahan_Project.DTO.Users;
using ASP.NET_imtahan_Project.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ASP.NET_imtahan_Project.Controller;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register([FromBody] RegisterRequestDto registerRequest)
    {
        var result = await _service.RegisterAsync(registerRequest);
        return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, "User registered successfully"));
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(
        [FromBody] LoginRequestDto loginRequest)
    {
        var result = await _service.LoginAsync(loginRequest);
        return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, "Login successfully"));

    }

    [Authorize]
    [HttpPut("change-password")]
    public async Task<ActionResult<ApiResponse<bool>>> ChangePassword([FromBody] ChangePasswordDto changePassword)
    {
        var email = User.Identity?.Name;
        if (string.IsNullOrEmpty(email))
            return Unauthorized();

        var result = await _service.ChangePasswordAsync(email, changePassword);
        return Ok(ApiResponse<bool>.SuccessResponse(result, "Password changed successfully"));
    }


    [Authorize]
    [HttpDelete("delete-profile")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var result = await _service.DeleteOwnProfileAsync(userId);

        if (!result)
            return NotFound(ApiResponse<bool>.FailResponse("Profile not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Profile deleted successfully"));
    }

    [Authorize]
    [HttpPut("profile")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var email = User.Identity?.Name;
        if (string.IsNullOrEmpty(email))
            return Unauthorized();

        var result = await _service.UpdateProfileAsync(email, dto);
        return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, "Profile updated successfully"));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Refresh(
        [FromBody] RefreshTokenRequestDto refreshTokenRequest)
    {
        var result = await _service.RefreshTokenAsync(refreshTokenRequest);
        return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, "Token refresh successfully"));
    }
}
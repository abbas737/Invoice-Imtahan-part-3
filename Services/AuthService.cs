using ASP.NET_imtahan_Project.Data;
using ASP.NET_imtahan_Project.DTO.Auth;
using ASP.NET_imtahan_Project.DTO.Users;
using ASP.NET_imtahan_Project.Models;
using ASP.NET_imtahan_Project.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ASP.NET_imtahan_Project.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly InvoiceDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(UserManager<ApplicationUser> userManager, InvoiceDbContext context, IConfiguration configuration)
    {
        _userManager = userManager;
        _context = context;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
    {
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
            throw new InvalidOperationException("User with this email already exists.");

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            Name = dto.Name,
            Address = dto.Address,
            PhoneNumber = dto.PhoneNumber,
            CreatedAt = DateTimeOffset.UtcNow
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(",", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException(errors);
        }

        return await GenerateTokenAsync(user);
    }
    private async Task<AuthResponseDto> GenerateTokenAsync(ApplicationUser user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"];
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];
        var expirationMinutes = int.Parse(jwtSettings["ExpirationMinutes"]!);
        var refreshTokenExpirationDays = int.Parse(jwtSettings["refreshTokenExpirationDays"]!);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // İstifadəçinin rollarını al
        var roles = await _userManager.GetRolesAsync(user);

        // Claim-lər
        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
        new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        // JWT token yarat
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        // Refresh token yarat (sənin async method-un)
        var (refreshTokenEntity, refreshTokenString) = await CreateRefreshTokenJwtAsync(user.Id, refreshTokenExpirationDays);

        return new AuthResponseDto
        {
            AccessToken = tokenString,
            ExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes),
            RefreshToken = refreshTokenString,
            RefreshTokenExpiresAt = refreshTokenEntity.ExpiresAt,
            Email = user.Email ?? string.Empty,
            Roles = roles.ToList()
        };
    }

    private const string RefreshTokenType = "refresh";

    private async Task<(RefreshToken refreshToken, string jwt)> CreateRefreshTokenJwtAsync(Guid userId, int expirationDays)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var refreshSecretKey = jwtSettings["RefreshTokenSecretKey"];
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];

        var jti = Guid.NewGuid().ToString("N"); // unique identifier
        var expiresAt = DateTime.UtcNow.AddDays(expirationDays);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(refreshSecretKey!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>()
    {
        new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
        new Claim(JwtRegisteredClaimNames.Jti, jti),
        new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
        new Claim("token_type", RefreshTokenType)
    };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        var jwtString = new JwtSecurityTokenHandler().WriteToken(token);

        var refreshToken = new RefreshToken
        {
            JwtId = jti,
            UserId = userId,
            RefreshTokenValue = jwtString,
            ExpiresAt = expiresAt,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();

        return (refreshToken, jwtString);
    }
    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto)
    {
        var existingToken = await _context.RefreshTokens
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.RefreshTokenValue == dto.RefreshToken);

        if (existingToken == null || !existingToken.IsActive)
            throw new SecurityTokenException("Invalid refresh token");

        // revoke old token
        existingToken.RevokedAt = DateTimeOffset.UtcNow;

        return await GenerateTokenAsync(existingToken.User);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            throw new InvalidOperationException("Invalid email or password.");

        var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!passwordValid)
            throw new InvalidOperationException("Invalid email or password.");

        return await GenerateTokenAsync(user);
    }
    // Profile update (email və password xaric)
    public async Task<AuthResponseDto> UpdateProfileAsync(string email, UpdateProfileDto dto)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) throw new InvalidOperationException("User not found.");

        user.Name = dto.Name;
        user.Address = dto.Address;
        user.PhoneNumber = dto.PhoneNumber;
        user.UpdatedAt = DateTimeOffset.UtcNow;

        await _userManager.UpdateAsync(user);

        return new AuthResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email!,
            Address = user.Address,
            PhoneNumber = user.PhoneNumber
        };
    }


    public async Task<bool> ChangePasswordAsync(string email, ChangePasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return false;

        var result = await _userManager.ChangePasswordAsync(user, dto.OldPassword, dto.NewPassword);
        return result.Succeeded;
    }

    public async Task<bool> DeleteOwnProfileAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return false;

        var result = await _userManager.DeleteAsync(user);
        return result.Succeeded;
    }
}
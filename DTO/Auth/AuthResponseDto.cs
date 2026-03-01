namespace ASP.NET_imtahan_Project.DTO.Users;

// DTO for auth response
public class AuthResponseDto
{
    public Guid Id { get; set; }                     
    public string Name { get; set; } = string.Empty;   
    public string UserName { get; set; } = string.Empty; 
    public string Email { get; set; } = string.Empty;  
    public string? PhoneNumber { get; set; }          
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset CreatedAt { get; internal set; }
    public string? Address { get; internal set; }

    public string AccessToken { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
    public string RefreshToken { get; set; } = string.Empty;
    public DateTimeOffset RefreshTokenExpiresAt { get; set; }

    public List<string> Roles { get; set; } = new List<string>();

}

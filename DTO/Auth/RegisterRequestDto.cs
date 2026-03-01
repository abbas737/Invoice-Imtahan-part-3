namespace ASP.NET_imtahan_Project.DTO.Users;

public class RegisterRequestDto
{
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string? Address { get; set; }

    public string? PhoneNumber { get; set; }
}

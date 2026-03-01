namespace ASP.NET_imtahan_Project.DTO.Auth;

public class UpdateProfileDto
{
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
}

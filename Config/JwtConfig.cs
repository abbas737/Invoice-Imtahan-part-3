namespace ASP.NET_imtahan_Project.Config;

public class JwtConfig
{
    public const string SectionName = "JwtSettings";

    public string? SecretKey { get; set; }
    public string? Issuer { get; set; }
    public string? Audience { get; set; }
    public int ExpirationMinutes { get; set; }
    public int RefreshTokenExpirationDays { get; set; }
}

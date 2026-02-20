namespace ASP.NET_imtahan_Project.DTO.Customers;

/// <summary>
/// Müştəri yaratmaq üçün istifadə olunur
/// </summary>
public class CreateCustomerDto
{
    /// <summary>Müştərinin adı</summary>
    /// <example>Abbas</example>
    public string Name { get; set; } = string.Empty;


    /// <summary>
    /// Ünvan
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Email
    /// </summary>

    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Telefon nömrəsi
    /// </summary>
    public string? PhoneNumber { get; set; }
}

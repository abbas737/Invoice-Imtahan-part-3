namespace ASP.NET_imtahan_Project.DTO.Customers;

public class UpdateCustomerDto
{
    public string Name { get; set; } = null!;
    public string? Address { get; set; }
    public string Email { get; set; } = null!;
    public string? PhoneNumber { get; set; }
}



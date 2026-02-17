namespace ASP.NET_imtahan_Project.DTO;

public class InvoiceRowDto
{
    public Guid Id { get; set; }
    public string Service { get; set; } = null!;
    public decimal Quantity { get; set; }
    public decimal Amount { get; set; }
    public decimal Sum => Quantity * Amount;
}



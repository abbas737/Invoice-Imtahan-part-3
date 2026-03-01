using ASP.NET_imtahan_Project.Models;

public class InvoiceRow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid InvoiceId { get; set; }
    public Invoice Invoice { get; set; } = null!;

    public string Service { get; set; } = null!;
    public decimal Quantity { get; set; }
    public decimal Amount { get; set; }

    public decimal Sum => Quantity * Amount;
}
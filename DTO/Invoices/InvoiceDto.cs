using ASP.NET_imtahan_Project.DTO.InvoiceRows;

namespace ASP.NET_imtahan_Project.DTO.Invoices;

public class InvoiceDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public List<InvoiceRowDto> Rows { get; set; } = new List<InvoiceRowDto>();
    public decimal TotalSum { get; set; }
    public string? Comment { get; set; }
    public string Status { get; set; } = null!;
}



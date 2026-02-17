namespace ASP.NET_imtahan_Project.DTO;

public class CreateInvoiceDto
{
    public Guid CustomerId { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public List<CreateInvoiceRowDto> Rows { get; set; } = new List<CreateInvoiceRowDto>();
    public string? Comment { get; set; }
}



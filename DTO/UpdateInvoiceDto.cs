namespace ASP.NET_imtahan_Project.DTO;

public class UpdateInvoiceDto
{
    public Guid Id { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public List<CreateInvoiceRowDto> Rows { get; set; } = new List<CreateInvoiceRowDto>();
    public string? Comment { get; set; }
}



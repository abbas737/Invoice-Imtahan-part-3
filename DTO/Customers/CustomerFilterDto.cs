namespace ASP.NET_imtahan_Project.DTO.Customers;

public class CustomerFilterDto
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public bool? IsActive { get; set; }


    public int Page { get; set; }
    public int PageSize { get; set; }


    public string? SortBy { get; set; }
    public string? SortOrder { get; set; }
}



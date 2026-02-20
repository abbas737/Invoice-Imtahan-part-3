using ASP.NET_imtahan_Project.Common;
using ASP.NET_imtahan_Project.DTO.Customers;

namespace ASP.NET_imtahan_Project.Services.Interfaces;

public interface ICustomerService
{
    Task<CustomerDto> AddCustomerAsync(CreateCustomerDto dto);
    Task<CustomerDto?> GetCustomerByIdByIdAsync(Guid id);
    Task<PagedResult<CustomerDto>> GetCustomersAsync(CustomerFilterDto filter);
    Task<CustomerDto?> UpdateCustomerAsync(Guid id, UpdateCustomerDto dto);
    Task<bool> DeleteCustomerHardAsync(Guid id);
    Task<bool> ArchiveCustomerAsync(Guid id);
}

using ASP.NET_imtahan_Project.Common;
using ASP.NET_imtahan_Project.DTO.Customers;

namespace ASP.NET_imtahan_Project.Services.Interfaces;

public interface ICustomerService
{
    Task<CustomerDto> AddCustomerAsync(CreateCustomerDto dto, Guid userId);
    Task<CustomerDto?> GetCustomerByIdByIdAsync(Guid id, Guid userId);
    Task<PagedResult<CustomerDto>> GetCustomersAsync(CustomerFilterDto filter, Guid userId);
    Task<CustomerDto?> UpdateCustomerAsync(Guid id, UpdateCustomerDto dto, Guid userId);
    Task<bool> DeleteCustomerHardAsync(Guid id, Guid userId);
    Task<bool> ArchiveCustomerAsync(Guid id, Guid userId);
}

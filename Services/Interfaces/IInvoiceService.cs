using ASP.NET_imtahan_Project.Common;
using ASP.NET_imtahan_Project.DTO.Invoices;
using ASP.NET_imtahan_Project.Models;

namespace ASP.NET_imtahan_Project.Services.Interfaces;

public interface IInvoiceService
{
    Task<InvoiceDto> CreateInvoiceAsync(CreateInvoiceDto dto);
    Task<InvoiceDto?> GetInvoiceByIdByIdAsync(Guid id);
    Task<PagedResult<InvoiceDto>> GetInvoicesAsync(InvoiceFilterDto filter);
    Task<bool> UpdateInvoiceAsync(Guid id, UpdateInvoiceDto dto);
    Task<bool> DeleteInvoiceHardAsync(Guid id);
    Task<bool> ArchiveInvoiceAsync(Guid id);
    Task<bool> ChangeInvoiceStatusAsync(Guid id, InvoiceStatus status);
}

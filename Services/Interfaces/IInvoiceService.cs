using ASP.NET_imtahan_Project.Common;
using ASP.NET_imtahan_Project.DTO.Invoices;
using ASP.NET_imtahan_Project.Models;

namespace ASP.NET_imtahan_Project.Services.Interfaces;

public interface IInvoiceService
{
    Task<InvoiceDto> CreateInvoiceAsync(CreateInvoiceDto dto, Guid userId);

    Task<InvoiceDto?> GetInvoiceByIdByIdAsync(Guid id, Guid userId);

    Task<PagedResult<InvoiceDto>> GetInvoicesAsync(InvoiceFilterDto filter, Guid userId);

    Task<bool> UpdateInvoiceAsync(Guid id, UpdateInvoiceDto dto, Guid userId);

    Task<bool> DeleteInvoiceHardAsync(Guid id, Guid userId);

    Task<bool> ArchiveInvoiceAsync(Guid id, Guid userId);

    Task<bool> ChangeInvoiceStatusAsync(Guid id, InvoiceStatus status, Guid userId);
}

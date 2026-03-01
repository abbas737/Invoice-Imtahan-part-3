using ASP.NET_imtahan_Project.Common;
using ASP.NET_imtahan_Project.Data;
using ASP.NET_imtahan_Project.DTO.Invoices;
using ASP.NET_imtahan_Project.Models;
using ASP.NET_imtahan_Project.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_imtahan_Project.Services;

public class InvoiceService : IInvoiceService
{
    private readonly InvoiceDbContext _context;
    private readonly IMapper _mapper;

    public InvoiceService(InvoiceDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<InvoiceDto> CreateInvoiceAsync(CreateInvoiceDto dto, Guid userId)
    {
        var invoice = _mapper.Map<Invoice>(dto);

        invoice.UserId = userId; 
        invoice.Status = InvoiceStatus.Created;
        invoice.CreatedAt = DateTimeOffset.UtcNow;
        invoice.UpdatedAt = DateTimeOffset.UtcNow;

        invoice.Rows = dto.Rows.Select(r => new InvoiceRow
        {
            Service = r.Service,
            Quantity = r.Quantity,
            Amount = r.Amount
        }).ToList();

        invoice.TotalSum = invoice.Rows.Sum(r => r.Sum);

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        return _mapper.Map<InvoiceDto>(invoice);
    }

    public async Task<InvoiceDto?> GetInvoiceByIdByIdAsync(Guid id, Guid userId)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Rows)
            .FirstOrDefaultAsync(x => x.Id == id
                                   && x.UserId == userId
                                   && x.DeletedAt == null);

        if (invoice == null) return null;

        return _mapper.Map<InvoiceDto>(invoice);
    }

    public async Task<PagedResult<InvoiceDto>> GetInvoicesAsync(InvoiceFilterDto filter, Guid userId)
    {
        var query = _context.Invoices
            .Include(x => x.Rows)
            .Where(x => x.UserId == userId && x.DeletedAt == null)
            .AsQueryable();

        if (filter.CustomerId.HasValue)
            query = query.Where(x => x.CustomerId == filter.CustomerId.Value);

        if (filter.FromDate.HasValue)
            query = query.Where(x => x.StartDate >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(x => x.EndDate <= filter.ToDate.Value);

        if (!string.IsNullOrWhiteSpace(filter.SortBy))
        {
            bool descending = string.Equals(filter.SortOrder, "desc", StringComparison.OrdinalIgnoreCase);

            query = filter.SortBy.ToLower() switch
            {
                "startdate" => descending ? query.OrderByDescending(x => x.StartDate) : query.OrderBy(x => x.StartDate),
                "enddate" => descending ? query.OrderByDescending(x => x.EndDate) : query.OrderBy(x => x.EndDate),
                "totalsum" => descending ? query.OrderByDescending(x => x.TotalSum) : query.OrderBy(x => x.TotalSum),
                "createdat" => descending ? query.OrderByDescending(x => x.CreatedAt) : query.OrderBy(x => x.CreatedAt),
                _ => query.OrderByDescending(x => x.CreatedAt)
            };
        }
        else
        {
            query = query.OrderByDescending(x => x.CreatedAt);
        }

        var totalCount = await query.CountAsync();

        var page = filter.Page <= 0 ? 1 : filter.Page;
        var pageSize = filter.PageSize <= 0 ? 10 : filter.PageSize;

        var invoices = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return PagedResult<InvoiceDto>.Create(
            _mapper.Map<List<InvoiceDto>>(invoices),
            page,
            pageSize,
            totalCount);
    }

    public async Task<bool> UpdateInvoiceAsync(Guid id, UpdateInvoiceDto dto, Guid userId)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Rows)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

        if (invoice is null) return false;
        if (invoice.Status != InvoiceStatus.Created) return false;

        invoice.StartDate = dto.StartDate;
        invoice.EndDate = dto.EndDate;
        invoice.Comment = dto.Comment;
        invoice.UpdatedAt = DateTimeOffset.UtcNow;

        invoice.Rows.Clear();

        foreach (var row in dto.Rows)
        {
            invoice.Rows.Add(new InvoiceRow
            {
                Service = row.Service,
                Quantity = row.Quantity,
                Amount = row.Amount
            });
        }

        invoice.TotalSum = invoice.Rows.Sum(r => r.Sum);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteInvoiceHardAsync(Guid id, Guid userId)
    {
        var invoice = await _context.Invoices
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

        if (invoice == null) return false;
        if (invoice.Status != InvoiceStatus.Created) return false;

        _context.Invoices.Remove(invoice);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ArchiveInvoiceAsync(Guid id, Guid userId)
    {
        var invoice = await _context.Invoices
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

        if (invoice == null) return false;

        invoice.DeletedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ChangeInvoiceStatusAsync(Guid id, InvoiceStatus status, Guid userId)
    {
        var invoice = await _context.Invoices
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

        if (invoice == null) return false;

        invoice.Status = status;
        invoice.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    
}

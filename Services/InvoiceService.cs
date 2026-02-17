using ASP.NET_imtahan_Project.Common;
using ASP.NET_imtahan_Project.Data;
using ASP.NET_imtahan_Project.DTO;
using ASP.NET_imtahan_Project.Models;
using ASP.NET_imtahan_Project.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_imtahan_Project.Services;

public class InvoiceService : IInvoiceService
{
    private readonly InvoiceDbContext _context;
    private readonly IMapper _mapper;

    public InvoiceService(InvoiceDbContext db, IMapper mapper)
    {
        _context = db;
        _mapper = mapper;
    }

    public async Task<InvoiceDto> CreateInvoiceAsync(CreateInvoiceDto dto)
    {
        var invoice = _mapper.Map<Invoice>(dto);

        invoice.CreatedAt = DateTimeOffset.UtcNow;
        invoice.UpdatedAt = DateTimeOffset.UtcNow;

        invoice.Rows = dto.Rows.Select(r => new InvoiceRow
        {
            Service = r.Service,
            Quantity = r.Quantity,
            Amount = r.Amount
        }).ToList();

        invoice.TotalSum = invoice.Rows.Sum(r => r.Quantity * r.Amount);

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        var createdInvoice = await _context.Invoices
            .Include(i => i.Rows)
            .FirstOrDefaultAsync(i => i.Id == invoice.Id);

        return _mapper.Map<InvoiceDto>(createdInvoice);
    }


     public async Task<InvoiceDto?> GetInvoiceByIdByIdAsync(Guid id)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Rows)
            .FirstOrDefaultAsync(i => i.Id == id);
        if (invoice == null) return null;

        return _mapper.Map<InvoiceDto>(invoice);
    }

    public async Task<PagedResult<InvoiceDto>> GetInvoicesAsync(
      int page,
      int pageSize)
    {
        // təhlükəsizlik
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 10 : pageSize;

        var query = _context.Invoices
            .Where(i => i.DeletedAt == null)
            .Include(i => i.Customer)
            .AsQueryable();

        var totalCount = await query.CountAsync();

        var invoices = await query
            .OrderByDescending(i => i.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var mapped = _mapper.Map<List<InvoiceDto>>(invoices);

        return PagedResult<InvoiceDto>.Create(
            mapped,
            page,
            pageSize,
            totalCount
        );
    }


    public async Task<bool> UpdateInvoiceAsync(Guid id, UpdateInvoiceDto dto)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Rows)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (invoice == null)
            return false;

        if (invoice.Status != InvoiceStatus.Created)
            return false;

        // Invoice əsas sahələri update
        invoice.StartDate = dto.StartDate;
        invoice.EndDate = dto.EndDate;
        invoice.Comment = dto.Comment;
        invoice.UpdatedAt = DateTimeOffset.UtcNow;

        // ================= ROWS =================

        foreach (var rowDto in dto.Rows)
        {
            var existingRow = invoice.Rows
                .FirstOrDefault(r => r.Id == rowDto.Id);

            if (existingRow != null)
            {
                // UPDATE
                existingRow.Service = rowDto.Service;
                existingRow.Quantity = rowDto.Quantity;
                existingRow.Amount = rowDto.Amount;
            }
            else
            {
                // ADD NEW
                invoice.Rows.Add(new InvoiceRow
                {
                    Id = Guid.NewGuid(),
                    InvoiceId = invoice.Id,
                    Service = rowDto.Service,
                    Quantity = rowDto.Quantity,
                    Amount = rowDto.Amount
                });
            }
        }

        // Silinmiş row-ları tap
        var dtoRowIds = dto.Rows.Select(r => r.Id).ToList();

        var rowsToRemove = invoice.Rows
            .Where(r => !dtoRowIds.Contains(r.Id))
            .ToList();

        foreach (var row in rowsToRemove)
        {
            _context.InvoiceRows.Remove(row);
        }

        // TotalSum yenidən hesablanır
        invoice.TotalSum = invoice.Rows.Sum(r => r.Quantity * r.Amount);

        await _context.SaveChangesAsync();

        return true;
    }




    public async Task<bool> DeleteInvoiceHardAsync(Guid id)
    {
        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice == null || invoice.Status != InvoiceStatus.Created) return false;

        _context.Invoices.Remove(invoice);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ArchiveInvoiceAsync(Guid id)
    {
        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice == null) return false;

        invoice.DeletedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ChangeInvoiceStatusAsync(Guid id, InvoiceStatus status)
    {
        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice == null) return false;

        invoice.Status = status;
        invoice.UpdatedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }
}

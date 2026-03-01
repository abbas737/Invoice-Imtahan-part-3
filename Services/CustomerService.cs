using ASP.NET_imtahan_Project.Data;
using ASP.NET_imtahan_Project.Models;
using ASP.NET_imtahan_Project.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ASP.NET_imtahan_Project.Common;
using ASP.NET_imtahan_Project.DTO.Customers;

namespace ASP.NET_imtahan_Project.Services;

public class CustomerService : ICustomerService
{
    private readonly InvoiceDbContext _context;
    private readonly IMapper _mapper;

    public CustomerService(InvoiceDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<CustomerDto> AddCustomerAsync(CreateCustomerDto dto, Guid userId)
    {
        var customer = _mapper.Map<Customer>(dto);

        customer.UserId = userId; // 🔥 VACİB
        customer.CreatedAt = DateTimeOffset.UtcNow;
        customer.UpdatedAt = DateTimeOffset.UtcNow;

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return _mapper.Map<CustomerDto>(customer);
    }

    public async Task<CustomerDto?> GetCustomerByIdByIdAsync(Guid id, Guid userId)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(x => x.Id == id
                                   && x.UserId == userId
                                   && x.DeletedAt == null);

        if (customer == null) return null;

        return _mapper.Map<CustomerDto>(customer);
    }

    public async Task<PagedResult<CustomerDto>> GetCustomersAsync(CustomerFilterDto filter, Guid userId)
    {
        var query = _context.Customers
            .Where(x => x.UserId == userId);

        if (!string.IsNullOrWhiteSpace(filter.Name))
            query = query.Where(x => x.Name.Contains(filter.Name));

        if (!string.IsNullOrWhiteSpace(filter.Email))
            query = query.Where(x => x.Email.Contains(filter.Email));

        if (filter.IsActive.HasValue)
        {
            query = filter.IsActive.Value
                ? query.Where(x => x.DeletedAt == null)
                : query.Where(x => x.DeletedAt != null);
        }

        query = query.OrderBy(x => x.Name);

        var totalCount = await query.CountAsync();

        var page = filter.Page <= 0 ? 1 : filter.Page;
        var pageSize = filter.PageSize <= 0 ? 10 : filter.PageSize;

        var customers = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return PagedResult<CustomerDto>.Create(
            _mapper.Map<List<CustomerDto>>(customers),
            page,
            pageSize,
            totalCount);
    }

    public async Task<CustomerDto?> UpdateCustomerAsync(Guid id, UpdateCustomerDto dto, Guid userId)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

        if (customer == null) return null;

        _mapper.Map(dto, customer);
        customer.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

        return _mapper.Map<CustomerDto>(customer); // 🔥 FIX
    }

    public async Task<bool> DeleteCustomerHardAsync(Guid id, Guid userId)
    {
        var customer = await _context.Customers
            .Include(c => c.Invoices)
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (customer == null) return false;

        if (customer.Invoices.Any(i => i.Status != InvoiceStatus.Created))
            return false;

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ArchiveCustomerAsync(Guid id, Guid userId)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

        if (customer == null) return false;

        customer.DeletedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }
}

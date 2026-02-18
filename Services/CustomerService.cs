using ASP.NET_imtahan_Project.Data;
using ASP.NET_imtahan_Project.DTO;
using ASP.NET_imtahan_Project.Models;
using ASP.NET_imtahan_Project.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ASP.NET_imtahan_Project.Common;

namespace ASP.NET_imtahan_Project.Services;

public class CustomerService : ICustomerService
{
    private readonly InvoiceDbContext _context;
    private readonly IMapper _mapper;

    public CustomerService(InvoiceDbContext db, IMapper mapper)
    {
        _context = db;
        _mapper = mapper;
    }

    public async Task<CustomerDto> AddCustomerAsync(CreateCustomerDto dto)
    {
        var customer = _mapper.Map<Customer>(dto);
        customer.CreatedAt = DateTimeOffset.UtcNow;
        customer.UpdatedAt = DateTimeOffset.UtcNow;

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return _mapper.Map<CustomerDto>(customer);
    }

    public async Task<CustomerDto?> GetCustomerByIdByIdAsync(Guid id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null) return null;

        return _mapper.Map<CustomerDto>(customer);
    }

    public async Task<PagedResult<CustomerDto>> GetCustomersAsync(CustomerFilterDto filter)
    {
        var query = _context.Customers.AsQueryable();

       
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



        if (!string.IsNullOrWhiteSpace(filter.SortBy))
        {
            bool descending = string.Equals(filter.SortOrder, "desc", StringComparison.OrdinalIgnoreCase);

            query = filter.SortBy.ToLower() switch
            {
                "name" => descending ? query.OrderByDescending(x => x.Name) : query.OrderBy(x => x.Name),
                "email" => descending ? query.OrderByDescending(x => x.Email) : query.OrderBy(x => x.Email),
                "createdat" => descending ? query.OrderByDescending(x => x.CreatedAt) : query.OrderBy(x => x.CreatedAt),
                _ => query.OrderBy(x => x.Name)
            };
        }
        else
        {
            // default ordering
            query = query.OrderBy(x => x.Name);
        }

        var totalCount = await query.CountAsync();

        // 🔢 Pagination
        var page = filter.Page <= 0 ? 1 : filter.Page;
        var pageSize = filter.PageSize <= 0 ? 10 : filter.PageSize;

        var customers = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var mapped = _mapper.Map<List<CustomerDto>>(customers);

        return PagedResult<CustomerDto>.Create(mapped, page, pageSize, totalCount);
    }



    public async Task<CustomerDto?> UpdateCustomerAsync(Guid id, UpdateCustomerDto dto)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer is null) return null;

        _mapper.Map(dto, customer);
        customer.UpdatedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();
        return _mapper.Map<CustomerDto>(dto);
    }

    public async Task<bool> DeleteCustomerHardAsync(Guid id)
    {
        var customer = await _context.Customers
            .Include(c => c.Invoices)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null) return false;
        if (customer.Invoices.Any(i => i.Status != InvoiceStatus.Created)) return false;

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ArchiveCustomerAsync(Guid id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null) return false;

        customer.DeletedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }
}

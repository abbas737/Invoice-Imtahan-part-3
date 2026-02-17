using ASP.NET_imtahan_Project.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_imtahan_Project.Data;

public class InvoiceDbContext : IdentityDbContext<IdentityUser>
{
    public InvoiceDbContext(DbContextOptions<InvoiceDbContext> options)
        : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceRow> InvoiceRows => Set<InvoiceRow>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Customer → Invoice (1-N)
        builder.Entity<Customer>()
            .HasMany(c => c.Invoices)
            .WithOne(i => i.Customer)
            .HasForeignKey(i => i.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Invoice → InvoiceRow (1-N)
        builder.Entity<Invoice>()
            .HasMany(i => i.Rows)
            .WithOne(r => r.Invoice)
            .HasForeignKey(r => r.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        // 🔥 Decimal precision düzəlişi
        builder.Entity<InvoiceRow>()
            .Property(x => x.Quantity)
            .HasPrecision(18, 4);

        builder.Entity<InvoiceRow>()
            .Property(x => x.Amount)
            .HasPrecision(18, 2);

        builder.Entity<Invoice>()
            .Property(x => x.TotalSum)
            .HasPrecision(18, 2);

        builder.Entity<InvoiceRow>()
       .Ignore(r => r.Sum);
    }
}

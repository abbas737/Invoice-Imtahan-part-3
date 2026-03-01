using ASP.NET_imtahan_Project.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_imtahan_Project.Data;

public class InvoiceDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public InvoiceDbContext(DbContextOptions<InvoiceDbContext> options)
         : base(options) { }

    public DbSet<ApplicationUser> applicationUsers => Set<ApplicationUser>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceRow> InvoiceRows => Set<InvoiceRow>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Customer 
        builder.Entity<Customer>()
            .HasMany(c => c.Invoices)
            .WithOne(i => i.Customer)
            .HasForeignKey(i => i.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Invoice 
        builder.Entity<Invoice>()
            .HasMany(i => i.Rows)
            .WithOne(r => r.Invoice)
            .HasForeignKey(r => r.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        // InvoiceRow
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

        // User
        builder.Entity<Customer>()
       .HasOne(c => c.User)
       .WithMany(u => u.Customers)
       .HasForeignKey(c => c.UserId)
       .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Invoice>()
            .HasOne(i => i.User)
            .WithMany(u => u.Invoices)
            .HasForeignKey(i => i.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Refresh Token
        builder.Entity<RefreshToken>()
            .HasOne(r => r.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

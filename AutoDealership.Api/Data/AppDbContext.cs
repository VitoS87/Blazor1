using AutoDealership.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoDealership.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { 
        Database.EnsureCreated();
    }

    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Seller> Sellers => Set<Seller>();
    public DbSet<Sale> Sales => Set<Sale>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Car>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Vin).HasMaxLength(17).IsRequired();
            e.HasIndex(x => x.Vin).IsUnique();
            e.Property(x => x.Brand).HasMaxLength(50).IsRequired();
            e.Property(x => x.Model).HasMaxLength(50).IsRequired();
            e.Property(x => x.CarClass).HasMaxLength(30).IsRequired();
            e.Property(x => x.Color).HasMaxLength(30);
            e.Property(x => x.Price).HasColumnType("decimal(18,2)");
        });

        b.Entity<Customer>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.LastName).HasMaxLength(50).IsRequired();
            e.Property(x => x.FirstName).HasMaxLength(50).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(20);
            e.Property(x => x.Email).HasMaxLength(100);
        });

        b.Entity<Seller>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.LastName).HasMaxLength(50).IsRequired();
            e.Property(x => x.FirstName).HasMaxLength(50).IsRequired();
            e.Property(x => x.Position).HasMaxLength(50);
        });

        b.Entity<Sale>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Amount).HasColumnType("decimal(18,2)");

            e.HasOne(x => x.Car).WithMany(x => x.Sales)
                .HasForeignKey(x => x.CarId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Customer).WithMany(x => x.Purchases)
                .HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Seller).WithMany(x => x.Sales)
                .HasForeignKey(x => x.SellerId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
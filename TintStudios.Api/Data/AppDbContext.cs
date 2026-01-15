using Microsoft.EntityFrameworkCore;
using TintStudios.Api.Models;

namespace TintStudios.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<Booking> Bookings => Set<Booking>();
    


    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Service>()
                .Property(s => s.BasePrice)
                .HasPrecision(10, 2);

            base.OnModelCreating(modelBuilder);
        }


    }
}


using Microsoft.EntityFrameworkCore;
using Programări_Salon_Proiect_Data.Models;

namespace Programări_Salon_Proiect_Data.Data;

public class SalonDbContext : DbContext
{
    public SalonDbContext(DbContextOptions<SalonDbContext> options) : base(options) { }
    public DbSet<Client> Clients { get; set; } = null!;
    public DbSet<Service> Services { get; set; } = null!;
    public DbSet<Programare> Programari { get; set; } = null!;
     protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Client>().ToTable("Client");
            modelBuilder.Entity<Service>().ToTable("Service");
            modelBuilder.Entity<Programare>().ToTable("Programari");

            base.OnModelCreating(modelBuilder);
        }
}
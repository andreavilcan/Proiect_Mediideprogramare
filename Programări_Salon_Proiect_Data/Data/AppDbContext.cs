using Microsoft.EntityFrameworkCore;
using Programări_Salon_Proiect_Data.Models;

namespace Programări_Salon_Proiect_Data.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Programare> Programari => Set<Programare>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Programare>()
            .HasIndex(p => new { p.ClientId, p.DataOra })
            .IsUnique();
    }
}
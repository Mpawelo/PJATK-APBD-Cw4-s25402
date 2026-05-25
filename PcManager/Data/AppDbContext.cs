using Microsoft.EntityFrameworkCore;
using PcManager.Models;

namespace PcManager.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<PC> PCs { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PCComponent>()
            .HasKey(pc => new { pc.PCId, pc.ComponentCode });

        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Processor" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Random Access Memory" }
        );

        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer { Id = 1, Abbreviation = "INT", FullName = "Intel", FoundationDate = new DateTime(1968, 7, 18) },
            new ComponentManufacturer { Id = 2, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateTime(1969, 5, 1) },
            new ComponentManufacturer { Id = 3, Abbreviation = "NV", FullName = "Nvidia", FoundationDate = new DateTime(1993, 4, 5) }
        );

        modelBuilder.Entity<PC>().HasData(
            new PC { Id = 1, Name = "Gaming Beast X", Weight = 12.5f, Warranty = 36, CreatedAt = DateTime.Parse("2026-05-08T09:00:00"), Stock = 5 },
            new PC { Id = 2, Name = "Office Mini Pro", Weight = 4.2f, Warranty = 24, CreatedAt = DateTime.Parse("2026-04-15T13:30:00"), Stock = 12 },
            new PC { Id = 3, Name = "Home Media Center", Weight = 6.0f, Warranty = 24, CreatedAt = DateTime.Parse("2026-05-10T10:00:00"), Stock = 8 }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component { Code = "COMP000001", Name = "Intel Core i9-13900K", Description = "High end CPU", ComponentManufacturersId = 1, ComponentTypesId = 1 },
            new Component { Code = "COMP000002", Name = "AMD Ryzen 9 7950X", Description = "Top tier AMD CPU", ComponentManufacturersId = 2, ComponentTypesId = 1 },
            new Component { Code = "COMP000003", Name = "Nvidia RTX 4090", Description = "Ultimate GPU", ComponentManufacturersId = 3, ComponentTypesId = 2 }
        );

        modelBuilder.Entity<PCComponent>().HasData(
            new PCComponent { PCId = 1, ComponentCode = "COMP000001", Amount = 1 },
            new PCComponent { PCId = 1, ComponentCode = "COMP000003", Amount = 1 },
            new PCComponent { PCId = 2, ComponentCode = "COMP000002", Amount = 1 }
        );
    }
}
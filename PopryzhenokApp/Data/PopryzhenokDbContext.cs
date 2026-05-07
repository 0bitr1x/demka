using Microsoft.EntityFrameworkCore;
using PopryzhenokApp.Models;

namespace PopryzhenokApp.Data;

public class PopryzhenokDbContext : DbContext
{
    public PopryzhenokDbContext(DbContextOptions<PopryzhenokDbContext> options) : base(options) { }

    public DbSet<Agent> Agents { get; set; }
    public DbSet<AgentType> AgentTypes { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductSale> ProductSales { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Agent>(entity =>
        {
            entity.ToTable("Agent");
            entity.HasOne(d => d.AgentType).WithMany(p => p.Agents).HasForeignKey(d => d.AgentTypeID);
        });

        modelBuilder.Entity<AgentType>(entity =>
        {
            entity.ToTable("AgentType");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Product");
        });

        modelBuilder.Entity<ProductSale>(entity =>
        {
            entity.ToTable("ProductSale");
            entity.HasOne(d => d.Agent).WithMany(p => p.ProductSales).HasForeignKey(d => d.AgentID);
            entity.HasOne(d => d.Product).WithMany(p => p.ProductSales).HasForeignKey(d => d.ProductID);
        });
    }
}

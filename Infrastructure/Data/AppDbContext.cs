using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<ItemEntity> Items { get; set; } = null!;
        public DbSet<InventoryEntity> Inventories { get; set; } = null!;
        public DbSet<OrderEntity> Orders { get; set; } = null!;
        public DbSet<OrderItemEntity> OrderItems { get; set; } = null!;

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ItemEntity>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            });

            modelBuilder.Entity<InventoryEntity>(b =>
            {
                b.HasKey(x => x.ProductName);
                b.Property(x => x.ProductName).HasMaxLength(200);
                b.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<OrderEntity>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.PlacedOn);
                b.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");
                b.HasMany(o => o.Items).WithOne(i => i.Order).HasForeignKey(i => i.OrderId);
            });

            modelBuilder.Entity<OrderItemEntity>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.ProductName).IsRequired().HasMaxLength(200);
                b.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
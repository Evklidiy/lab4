using AutoPartsMVC.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace AutoPartsMVC.Data
{
    public class AutoPartsContext : DbContext
    {
        public AutoPartsContext(DbContextOptions<AutoPartsContext> options) : base(options) { }

        public DbSet<SparePart> SpareParts { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<SupplyBatch> SupplyBatches { get; set; }
        public DbSet<SupplyItem> SupplyItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Настройка decimal
            modelBuilder.Entity<SparePart>().Property(p => p.PurchasePrice).HasPrecision(18, 2);
            modelBuilder.Entity<SparePart>().Property(p => p.SalePrice).HasPrecision(18, 2);
            modelBuilder.Entity<SupplyItem>().Property(p => p.PurchasePrice).HasPrecision(18, 2);
        }
    }
}
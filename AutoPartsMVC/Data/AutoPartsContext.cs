using AutoPartsMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoPartsMVC.Data
{
    public class AutoPartsContext : DbContext
    {
        public AutoPartsContext(DbContextOptions<AutoPartsContext> options) : base(options) { }

        public DbSet<SparePart> SpareParts { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<SupplyBatch> SupplyBatches { get; set; }
        public DbSet<SupplyItem> SupplyItems { get; set; }

        // --- ДОБАВЛЕНО ПО ЗАМЕЧАНИЮ 3 ---
        // Теперь эти таблицы будут созданы в БД
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        // ---------------------------------

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Настройка точности для денег
            modelBuilder.Entity<SparePart>().Property(p => p.PurchasePrice).HasPrecision(18, 2);
            modelBuilder.Entity<SparePart>().Property(p => p.SalePrice).HasPrecision(18, 2);
            modelBuilder.Entity<SupplyItem>().Property(p => p.PurchasePrice).HasPrecision(18, 2);

            // Если используешь Sale/SaleItem, им тоже нужна точность
            modelBuilder.Entity<SaleItem>().Property(p => p.SalePrice).HasPrecision(18, 2);
        }
    }
}
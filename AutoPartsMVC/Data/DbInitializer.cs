using AutoPartsMVC.Models;

namespace AutoPartsMVC.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AutoPartsContext context)
        {
            context.Database.EnsureCreated();

            if (context.SpareParts.Any()) return;

            // 1. Запчасти
            var parts = new List<SparePart>();
            for (int i = 1; i <= 20; i++)
            {
                parts.Add(new SparePart
                {
                    Article = $"ART-{i}",
                    Name = $"Запчасть {i}",
                    Manufacturer = i % 2 == 0 ? "Bosch" : "Denso",
                    PurchasePrice = 100 * i,
                    SalePrice = 150 * i
                });
            }
            context.SpareParts.AddRange(parts);
            context.SaveChanges();

            // 2. Поставщики
            var suppliers = new List<Supplier>();
            for (int i = 1; i <= 5; i++)
            {
                suppliers.Add(new Supplier
                {
                    Name = $"OOO Поставщик {i}",
                    Contacts = $"+7900{i:D4}",
                    Rating = i
                });
            }
            context.Suppliers.AddRange(suppliers);
            context.SaveChanges();

            // 3. Поставки (Связываем с поставщиками)
            var random = new Random();
            for (int i = 1; i <= 20; i++)
            {
                context.SupplyBatches.Add(new SupplyBatch
                {
                    SupplierId = random.Next(1, 6), // ID от 1 до 5
                    Date = DateTime.Now.AddDays(-i),
                    Status = "Получена"
                });
            }
            context.SaveChanges();
        }
    }
}
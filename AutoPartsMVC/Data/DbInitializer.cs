using AutoPartsMVC.Models;
using Microsoft.EntityFrameworkCore; // Обязательно добавь этот using!

namespace AutoPartsMVC.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AutoPartsContext context)
        {
            // ИСПРАВЛЕНИЕ 1: Используем Migrations вместо EnsureCreated
            context.Database.Migrate();

            // Проверка, есть ли данные
            if (context.SpareParts.Any()) return;

            // ИСПРАВЛЕНИЕ 2: Больше данных (было 20, стало 50)
            int count = 50;

            // 1. Запчасти
            var parts = new List<SparePart>();
            for (int i = 1; i <= count; i++)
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

            // 2. Поставщики (сделаем 10 штук)
            var suppliers = new List<Supplier>();
            for (int i = 1; i <= 10; i++)
            {
                suppliers.Add(new Supplier
                {
                    Name = $"OOO Поставщик {i}",
                    Contacts = $"+7900{i:D4}",
                    Rating = (i % 5) + 1
                });
            }
            context.Suppliers.AddRange(suppliers);
            context.SaveChanges();

            // 3. Поставки
            var random = new Random();
            for (int i = 1; i <= count; i++)
            {
                context.SupplyBatches.Add(new SupplyBatch
                {
                    SupplierId = random.Next(1, 11), // ID от 1 до 10
                    Date = DateTime.Now.AddDays(-i),
                    Status = i % 2 == 0 ? "Получена" : "В пути"
                });
            }
            context.SaveChanges();

            // (Можно добавить генерацию для Sales и Stocks, если нужно, но 3 таблиц достаточно)
        }
    }
}
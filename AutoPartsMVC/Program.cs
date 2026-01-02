using AutoPartsMVC.Data;
using AutoPartsMVC.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Подключение БД
string connection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AutoPartsContext>(options => options.UseSqlServer(connection));

// 2. Добавляем сервисы MVC с настройкой профиля кэширования
builder.Services.AddControllersWithViews(options =>
{
    // Регистрируем профиль с именем "CachingVariant13"
    // Время: 2 * 13 + 240 = 266 секунд
    options.CacheProfiles.Add("CachingVariant13", new Microsoft.AspNetCore.Mvc.CacheProfile
    {
        Duration = 266,
        Location = Microsoft.AspNetCore.Mvc.ResponseCacheLocation.Any,
        NoStore = false
    });
});

var app = builder.Build();

// 3. Настройка конвейера
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Для CSS/JS

app.UseRouting();

app.UseAuthorization();

// 4. Подключаем наш Middleware инициализации БД
app.UseDbInitializer();

// 5. Маршрутизация по умолчанию (Controller/Action/Id)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
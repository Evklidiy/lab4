using AutoPartsMVC.Data;

namespace AutoPartsMVC.Middleware
{
    public class DbInitializerMiddleware
    {
        private readonly RequestDelegate _next;

        public DbInitializerMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context, IServiceProvider serviceProvider)
        {
            // Получаем контекст из Scoped сервисов
            using (var scope = serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AutoPartsContext>();
                // Инициализируем (проверка внутри Initialize, так что ок вызывать каждый раз или можно добавить сессию)
                DbInitializer.Initialize(dbContext);
            }

            await _next(context);
        }
    }

    public static class DbInitializerExtensions
    {
        public static IApplicationBuilder UseDbInitializer(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<DbInitializerMiddleware>();
        }
    }
}
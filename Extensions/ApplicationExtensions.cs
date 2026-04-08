using Microsoft.EntityFrameworkCore;
using Web.Data;

namespace Web.Extensions
{
    public static class ApplicationExtensions
    {
        public static void MigrateDatabase(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<QuizContext>();
            context.Database.Migrate(); // Применяет миграции
        }
    }
}
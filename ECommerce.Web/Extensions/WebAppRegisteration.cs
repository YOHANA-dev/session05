using ECommerce.Domin.Contracts;
using ECommerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Web.Extensions
{
    public static class WebAppRegisteration
    {
        public static async Task<WebApplication> MigrateDbAsync(this WebApplication app)
        {

            await using var Scope = app.Services.CreateAsyncScope();
            var dbContextService = Scope.ServiceProvider.GetRequiredService<StoreDbContext>();

            var pendingMigrations = await dbContextService.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
                await dbContextService.Database.MigrateAsync();

            //if (dbContextService.Database.GetPendingMigrations().Any())
            //    dbContextService.Database.Migrate();

            return app;

        }

        public static async Task<WebApplication> SeedDbAsync(this WebApplication app)
        {

            using var Scope = app.Services.CreateScope();
            var DataInitilizerService = Scope.ServiceProvider.GetRequiredService<IDataInitilizer>();
            await DataInitilizerService.InitilizeAsync();

            return app;
        }
    }
}
  
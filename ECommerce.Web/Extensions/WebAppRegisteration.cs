using ECommerce.Domin.Contracts;
using ECommerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Web.Extensions
{
    public static class WebAppRegisteration
    {
        public static async Task<WebApplication> MigrateDb(this WebApplication app)
        {
            await using var Scope = app.Services.CreateAsyncScope();
            var dbContextService = Scope.ServiceProvider.GetRequiredService<StoreDbContext>();

            var pendingMigrations = await dbContextService.Database.GetAppliedMigrationsAsync();
            if (pendingMigrations.Any())
                await dbContextService.Database.MigrateAsync();

            return app;
        }

        public static async Task<WebApplication> SeedDb(this WebApplication app)
        {
            await using var Scope = app.Services.CreateAsyncScope();
            var DataInitilizerService = Scope.ServiceProvider.GetRequiredService<IDataInitilizer>();
            await DataInitilizerService.Initilize();
            return app;
        }
    }
}

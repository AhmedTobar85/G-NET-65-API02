using ECommerceProject.Domain.Contracts;

namespace ECommerceProject.Api.Extentions
{
    public static class WebApplicationExtentions
    {
        public static async Task<WebApplication> SeedDataAndMigrateAsync(this WebApplication app,CancellationToken ct = default)
        {
            using var scope = app.Services.CreateScope();
            var seeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");
            await seeder.SeedDataAsync(ct);
            return app;
        }

    }
}

using ECommerceProject.Domain.Contracts;
using ECommerceProject.Domain.Entities;
using ECommerceProject.Infrastructure.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;
using System.Text.Json;

namespace ECommerceProject.Infrastructure.DataSeeding
{
    public  class CatalogDataSeeder(ECommerceDbContext dbContext, ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public  async Task SeedDataAsync(CancellationToken ct = default)
        {
        
            var pendingMigration = dbContext.Database.GetPendingMigrations();
            if (pendingMigration.Any())
                await dbContext.Database.MigrateAsync(ct);

           
            var seedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeed");
            await SeedIfEmptyAsync<ProductBrand, int>(seedRoot, "brands.json", ct);
            await SeedIfEmptyAsync<ProductType, int>(seedRoot, "types.json", ct);
             await SeedIfEmptyAsync<Product, int>(seedRoot, "products.json", ct);
            var result = await dbContext.SaveChangesAsync(ct);
            if (result > 0)
                logger.LogInformation($"{result} Rows Added");
            else
                logger.LogInformation("Database Already Seeded");

        }
        private async Task SeedIfEmptyAsync<T, TKey>(string rootPath, string fileName,CancellationToken ct) where T : BaseEntity<TKey>
        {
            if (await dbContext.Set<T>().AnyAsync(ct))
             {
                logger.LogInformation("Table Already Has Data");

                return;
            }

            var filePath = Path.Combine(rootPath, fileName);
            if(!Path.Exists(filePath))
            {
                logger.LogWarning($"File{fileName} Is Not Exist");
                return;
            }
         using  var fileStream = File.OpenRead(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

         var items=  await JsonSerializer.DeserializeAsync<List<T>>(fileStream, options);
            if (items?.Any() ?? false)
              await  dbContext.Set<T>().AddRangeAsync(items);

        }
    }
}

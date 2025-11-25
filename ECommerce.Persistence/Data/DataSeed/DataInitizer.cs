using ECommerce.Domin.Contracts;
using ECommerce.Domin.Enities;
using ECommerce.Domin.Enities.ProductModule;
using ECommerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Persistence.Data.DataSeed
{
    public class DataInitizer : IDataInitilizer
    {
        private readonly StoreDbContext _dbContext;

        public DataInitizer(StoreDbContext dbContext)
        {
            _dbContext=dbContext;
        }
        public async Task Initilize()
        {
            try
            {
                var HasProducts = await _dbContext.products.AnyAsync();
                var HasBrands   = await _dbContext.ProductBrands.AnyAsync();
                var HasTypes    = await _dbContext.ProductTypes.AnyAsync();
                if (HasProducts && HasBrands && HasTypes) return;

                if (!HasBrands)
                    await SeedDataFromJson<ProductBrand, int>("brands.json", _dbContext.ProductBrands);
                if (!HasTypes)
                    await SeedDataFromJson<ProductType, int>("types.json", _dbContext.ProductTypes);
                _dbContext.SaveChanges();
                if (!HasProducts)
                    await SeedDataFromJson<Product, int>("products.json", _dbContext.products);
                _dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Data Seed Failed : {ex}");
            }
        }

        private async Task SeedDataFromJson<T , TKey>(string fileName , DbSet<T> dbset) where T : BaseEntity<TKey>
        {
            // filePath
            // C:\Users\LENOVO\OneDrive\سطح المكتب\a backend course\API_Project_learn\ECommerce.Web.Solution\ECommerce.Persistence\Data\DataSeed\JSONFiles\
            var FilePath = @"..\ECommerce.Web.Solution\ECommerce.Persistence\Data\DataSeed\JSONFiles\" + fileName;

            if (!File.Exists(FilePath)) throw new FileNotFoundException($"File {fileName} not found !");

            try
            {
                using var DataStream = File.OpenRead(FilePath);

                var Data = JsonSerializer.Deserialize<List<T>>(DataStream, new JsonSerializerOptions()
                {
                    PropertyNameCaseInsensitive = true,
                });

                if (Data != null)
                {
                    await dbset.AddRangeAsync(Data);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to Read Data From Json : {ex}");
            }

        }
    }
}

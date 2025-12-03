using ECommerce.Domin.Contracts;
using ECommerce.Domin.Entities.ProductModule;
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

    public class DataIntilizer : IDataInitilizer
    {
        private readonly StoreDbContext _dbContext;

        public DataIntilizer(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task InitilizeAsync()
        {

            try
            {
                var HasProducts = await _dbContext.Products.AnyAsync();
                var HasBrands = await _dbContext.ProductBrands.AnyAsync();
                var HasTypes = await _dbContext.ProductTypes.AnyAsync();
                if (HasProducts && HasBrands && HasTypes) return;
                // return هنا بمعنى متكملش اخرج بره 


                 
                if (!HasBrands)
                    await SeedDataFromJsonAsync<ProductBrand, int>("brands.json", _dbContext.ProductBrands);
                if (!HasTypes)
                    await SeedDataFromJsonAsync<ProductType, int>("types.json", _dbContext.ProductTypes);
                _dbContext.SaveChanges();

                if (!HasProducts)
                    await SeedDataFromJsonAsync<Product, int>("products.json", _dbContext.Products);
                _dbContext.SaveChanges();

                // انا هنا عملت 2 سيف اتشينجس ليه علشان لو عملت سيف اتشينجس وحده ليهم كلهم هيفيل و  HasBrands HasTypes و فا لازم الاول اعمل سيف اتجنجس لل و بعد كده اعمل سيفاتشنجس لل Products 


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Data Seeding Failed : {ex}");

            }




        }
        private async Task SeedDataFromJsonAsync<T, TKey>(string fileName, DbSet<T> dbSet) where T : BaseEntity<TKey>
        {

            //E:\__ROUTE\08 ASP.NET Core Web  API\API\ECommerce.Web\ECommerce.Persistence\Data\DataSeed\JSONFiles\

            var FilePath = @"..\ECommerce.Persistence\Data\DataSeed\JSONFiles\" + fileName;
            // .. ==> معناها اخرج بره 
            if (!File.Exists(FilePath)) throw new FileNotFoundException($" File {fileName} Not Found !");

            try
            {
                using var DataStream = File.OpenRead(FilePath);

                var Data = JsonSerializer.Deserialize<List<T>>(DataStream, new JsonSerializerOptions()
                {
                    PropertyNameCaseInsensitive = true,
                });


                if (Data is not null)
                {
                    await dbSet.AddRangeAsync(Data);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to Read Data From JSON : {ex}");

            }

        }
    }
}

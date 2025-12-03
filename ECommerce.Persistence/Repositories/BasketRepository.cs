using ECommerce.Domin.Contracts;
using ECommerce.Domin.Entities.BasketModule;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Persistence.Repositories
{
    public class BasketRepository : IBasketRepository
    {
        // need to Connection to Redis server ===> IConnectionMultiplexer from StackExchange.Redis

        // bacoese Redis is a NoSQL database so we will use StackExchange.Redis package to connect to Redis server

        private readonly IDatabase _database;
        public BasketRepository(IConnectionMultiplexer connection ) 
        {
            _database = connection.GetDatabase();
        } // don't forget to register Service in Container [Program.cs]

        public async Task<CustomerBasket> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeToLive = null)
        {
           var JsonBasket = JsonSerializer.Serialize(basket); // convert C# object to Json string
            var IsCreatedOrUpdated = await _database.StringSetAsync(basket.Id, JsonBasket, (timeToLive == default) ? TimeSpan.FromDays(7) : timeToLive); // if timeToLive is null set it to 7 days by default
            if (IsCreatedOrUpdated)
            {  
                var Basket = await _database.StringGetAsync(basket.Id); // get the basket from Redis server

                return JsonSerializer.Deserialize<CustomerBasket>(Basket!);// convert Json string to C# object and return it
            }
            else
            {
                return null!;
            }
        }

        public async Task<bool> DeleteBasketAsync(string basketId)
        {
           return await _database.KeyDeleteAsync(basketId);
        }

        public async Task<CustomerBasket?> GetBasketAsync(string basketId)
        {
            var Basket = await _database.StringGetAsync(basketId);

            if (Basket.IsNullOrEmpty)
            {
                return null;
            }
            else
            {
                return JsonSerializer.Deserialize<CustomerBasket>(Basket!);
            }

        }
    }
}

using ECommerce.Domin.Contracts;
using ECommerce.Domin.Enities.BasketModule;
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
        private readonly IDatabase _database;

        // Connect from redis => IConnectionMultiplexer
        public BasketRepository(IConnectionMultiplexer connection)
        {
            _database=connection.GetDatabase();
        }
        public async Task<CustomerBasket?> CreateOrUpdataBasketAsync(CustomerBasket basket, TimeSpan TimeToLive = default)
        {
            var jsonBasket = JsonSerializer.Serialize(basket); // json
            var IsCreatedUpdated = await _database.StringSetAsync(basket.Id , jsonBasket , (TimeToLive == default)? TimeSpan.FromDays(7):TimeToLive);
            if (IsCreatedUpdated)
            {
                var Basket = await _database.StringGetAsync(basket.Id);
                return JsonSerializer.Deserialize<CustomerBasket>(Basket!);
            }
            else
            {
                return null;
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
                return null;
            else
                return JsonSerializer.Deserialize<CustomerBasket>(Basket!);
        }
    }
}

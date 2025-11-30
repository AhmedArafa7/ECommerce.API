using ECommerce.Domin.Enities.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Contracts
{
    public interface IBasketRepository
    {
        Task<CustomerBasket?> GetBasketAsync(string basketId);
        // TTL => Time to Live
        Task<CustomerBasket?> CreateOrUpdataBasketAsync(CustomerBasket basket ,TimeSpan TimeToLive = default);

        Task<bool> DeleteBasketAsync(string basketId);
    }
}

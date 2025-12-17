using ECommerce.ServiceAbstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presentation.Attributes
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _durationInMin;
        public RedisCacheAttribute(int DurationInMin = 5)
        {
            _durationInMin = DurationInMin;
        }
        // Executed Asynchronously Before After EndPoint
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Get Cache Service
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
            // Register
            // Check If Cached Data Exist ?
            // Create CacheKey
            var cacheKey = CreateCacheKey(context.HttpContext.Request);
            // If Exist => Return Cached Data and Skip Executing the EndPoint
            var cacheValue = await cacheService.GetAsync(cacheKey);
            if (cacheValue is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = cacheValue,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }
            // If Not Exist => Continue Executing the EndPoint
            var ExecutedContext = await next.Invoke();
            if (ExecutedContext.Result is OkObjectResult result)
            {
                // Call SetAsync to Cache the Data
                await cacheService.SetAsync(cacheKey, result.Value!, TimeSpan.FromMinutes(_durationInMin));
            }
        }
        private string CreateCacheKey(HttpRequest request)
        {
            StringBuilder Key = new StringBuilder(); // api/Products/brandId
            Key.Append(request.Path);
            foreach (var item in request.Query.OrderBy(X => X.Key))
            {
                // api/products/brandId=1&typeId=2
                //api/products/typeId=2&brandId=1
                Key.Append($"|{item.Key}-{item.Value}");
            }
            return Key.ToString();
        }
    }
}

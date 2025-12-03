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

        ////// Executed after the action method is called
        ////// Executed After EndPoint
        ////public override void OnActionExecuted(ActionExecutedContext context)
        ////{
        ////    base.OnActionExecuted(context);
        ////}

        ////// Executed before the action method is called
        ////// Executing Before EndPoint
        ////public override void OnActionExecuting(ActionExecutingContext context)
        ////{
        ////    base.OnActionExecuting(context);
        ////}


        // Executed after the action method is called asynchronously
        // Executed Asynchronously Before , After EndPoint
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // 1- Get Cache Service
            #region 1- Get Cache Service

            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>(); // Register
            #endregion

            // 2- Check if Cache Data Exist ?
            // -- Create CacheKey
            #region 2- Check if Cache Data Exist ? & Create CacheKey
            var cacheKey = CreateCacheKey(context.HttpContext.Request);
            #endregion
            // 3- If Exist => Return Data and Skip Executing the EndPoint 
            #region If Exist =>
            var cacheValue = await cacheService.GetAsync(cacheKey);
            if (cacheValue is not null)
            {
                // Return Data from Cache
                context.Result = new ContentResult()
                {
                    Content = cacheValue,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                 return; // Skip Executing the EndPoint 
            }

            #endregion


            // 4- If Not Exist => Continue to Executing the EndPoint
            #region 4- If Not Exist => Continue to Executing the EndPoint

            var executedContext = await next.Invoke(); // Execute the EndPoint
            if (executedContext.Result is OkObjectResult result)
            {
                // 5- Store Data in Cache
                #region 5- Store Data in Cache
                await cacheService.SetAsync(cacheKey, result.Value!, TimeSpan.FromMinutes(5));
                #endregion
            }


            #endregion


        }


        private string CreateCacheKey(HttpRequest request)
        {
            StringBuilder Key = new StringBuilder(); // Key ---> api/Products
            Key.Append(request.Path);

            foreach (var item in request.Query.OrderBy(X => X.Key))
            {
                Key.Append($"|{Key}-{item.Value}");
            }
            return Key.ToString();

        }
    }
}


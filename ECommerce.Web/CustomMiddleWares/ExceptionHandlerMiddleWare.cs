using ECommerce.Services.Exceptions;
using Microsoft.AspNetCore.Mvc;
using static System.Net.Mime.MediaTypeNames;

namespace ECommerce.Web.CustomMiddleWares
{
    public class ExceptionHandlerMiddleWare
    {

        // Next Middleware in the Pipeline
        // 
        // 1- You must Inject RequestDelegate as Next Middleware to Ur CTOR
        // 2- Must have InvokeAsync Method with HttpContext as parameter
        // لو عايز اعمل ميدلوير لازم اعمل كلاس و جوه الكلاس ده اعمل الاتي
        // 1- اعمل كونستركتور بياخد RequestDelegate ك parameter
        // 2- اعمل ميثود اسمها InvokeAsync و بتاخد HttpContext ك parameter 
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlerMiddleWare> _logger;

        public ExceptionHandlerMiddleWare(RequestDelegate Next ,ILogger<ExceptionHandlerMiddleWare> logger)
        {
            _next = Next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next.Invoke(context);
                await HandelNotFoundEndPointAsync(context);
            }
            catch (Exception ex)
            {
                // Handle 500

                // Logger
                // logger Massage in Console 
                _logger.LogError(ex, "Something went wrong ");

                var Problem = new ProblemDetails()
                {
                    Title = "An Unexpected Error Occurred !",
                    Detail = ex.Message,
                    Instance = context.Request.Path, // URL
                   Status = ex switch
                   { NotFoundException => StatusCodes.Status404NotFound,
                   _=> StatusCodes.Status500InternalServerError
                   }
                };
                context.Response.StatusCode = Problem.Status.Value;

                await context.Response.WriteAsJsonAsync(Problem);
            }

        }

        private static async Task HandelNotFoundEndPointAsync(HttpContext context)
        {
            // 404 Not Found
            if (context.Response.StatusCode == StatusCodes.Status404NotFound)
            {
                var Problem = new ProblemDetails()
                {
                    Title = "The Resource You Are Looking For Not Found !",
                    Status = StatusCodes.Status404NotFound,
                    Detail = "The Resource You Are Looking For Not Found In Our System ",
                    Instance = context.Request.Path // URL
                };
                await context.Response.WriteAsJsonAsync(Problem);
            }
        }
    }
}



using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Factories
{
    public static class ApiResponseFactory
    {
        public static IActionResult GenerateApiValiddtionResponse(ActionContext actionContext)
        {

            var Errors = actionContext.ModelState.Where(X => X.Value.Errors.Count > 0)
                                                 .ToDictionary(X => X.Key, X => X.Value.Errors
                                                 .Select(E => E.ErrorMessage).ToArray());



            var Problem = new ProblemDetails
            {
                Title = "Validation Errors Occurred !",
                Detail = "One Or More Validation Errors Occurred .",
                Status = StatusCodes.Status400BadRequest,
                Extensions =
                        {
                            { "Error" , Errors }
                        }
            };
            return new BadRequestObjectResult(Problem);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TaskBoard.Models.Schemas;

namespace TaskBoard.Helper.Filters
{
    public class ValidationFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                context.Result = new OkObjectResult(new CommonResponseModel<Object>
                {
                    Data = errors,
                    IsSuccess = false,
                    Message = "Validation failed.",
                    StatusCode = StatusCodes.Status400BadRequest
                });

                return;
            }

            await next();
        }
    }
}
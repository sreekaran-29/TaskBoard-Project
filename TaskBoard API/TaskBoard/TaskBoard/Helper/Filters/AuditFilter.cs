using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using System.Text.Json;
using TaskBoard.Models;
using TaskBoard.Models.Model;

namespace TaskBoard.Helper.Filters
{
    public class AuditFilter : IAsyncActionFilter
    {
        private readonly APPDbContext dbContext;

        private readonly List<string> excludedRoutes = new List<string>
        {
            "GetAllTaskStatus", "GetAllTask", "Login"
        };

        public AuditFilter(APPDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var routeName = context.RouteData.Values["action"]?.ToString();
            if (excludedRoutes.Contains(routeName))
            {
                await next();
                return;
            }

            var userId = context.HttpContext.User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Anonymous";
            var requestBody = context.ActionArguments.Values.FirstOrDefault();
            var oldValue = requestBody != null ? JsonSerializer.Serialize(requestBody) : string.Empty;
            var executedContext = await next();

            var newValue = string.Empty;
            if (executedContext.Result is OkObjectResult okResult)
            {
                newValue = JsonSerializer.Serialize(okResult.Value);
            }

            var recordId = 0;
            if (context.RouteData.Values.TryGetValue("id", out var idValue))
            {
                int.TryParse(idValue?.ToString(), out recordId);
            }

            await dbContext.auditLogs.AddAsync(new AuditLogs
            {
                UserId = userId,
                Action = routeName ?? "Unknown",
                RecordId = recordId,
                OldValue = oldValue,
                NewValue = newValue,
                CreatedOn = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync();
        }
    }
}
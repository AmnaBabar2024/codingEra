using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TicTacToe_API.Filters
{
    public class ApiKeyAttribute : Attribute, IAsyncActionFilter
    {
        public const string ApiKeyHeaderName = "X-API-KEY";
        public const string ApiKeyValue = "My-super-secret-key-is-SCD-Project";

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (!context.HttpContext.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey))
            {
                context.Result = new ContentResult()
                {
                    StatusCode = 401,
                    Content = "API Key was not provided."
                };
                return;
            }

            if (!ApiKeyValue.Equals(extractedApiKey))
            {
                context.Result = new ContentResult()
                {
                    StatusCode = 403,
                    Content = "Unauthorized client."
                };
                return;
            }

            await next();
        }
    }
}

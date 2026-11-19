using Serilog;

namespace BSUIR_Lychyts.UI.Middleware
{
    public class LogMiddleware
    {
        private readonly RequestDelegate _next;

        public LogMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            await _next(httpContext);

            var statusCode = httpContext.Response.StatusCode;
            if (statusCode < 200 || statusCode > 299)
            {
                Log.Information("---> request{Path} returns {StatusCode}",
                    httpContext.Request.Path, statusCode);
            }
        }
    }

    public static class LogMiddlewareExtensions
    {
        public static IApplicationBuilder UseLogMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<LogMiddleware>();
        }
    }
}
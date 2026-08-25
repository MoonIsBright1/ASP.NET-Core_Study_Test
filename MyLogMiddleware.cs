namespace TodoApi
{
    public class MyLogMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<MyLogMiddleware> _logger;
        public MyLogMiddleware(RequestDelegate next,ILogger<MyLogMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {

            _logger.LogInformation(
                "Request:{Method}{Path}",
                context.Request.Method, 
                context.Request.Path);

            await _next(context);

            _logger.LogInformation(
                "Response:{StatesCode}",
                context.Response.StatusCode);
        }
    }

    public static class MylogMiddlewareExtensions
    {
        // 扩展方法：给IApplicationBuilder增加UseMyLogMiddleware方法
        public static IApplicationBuilder UseMylogMiddleware(this IApplicationBuilder app)
        { 
            return app.UseMiddleware<MyLogMiddleware>();
        }
    }
}

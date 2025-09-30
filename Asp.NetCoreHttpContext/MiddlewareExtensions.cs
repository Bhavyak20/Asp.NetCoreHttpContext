namespace Asp.NetCoreHttpContext
{
    /// <summary>
    /// This is used to add multiple middlewares,instaed of regestering each middleware one by one in Program.cs.
    /// We can craete a class and mention here using IApplicationBuilder to add multiple middlewares.
    /// </summary>
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseHttpContextMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<HttpContextMiddleware>();
        }
        public static IApplicationBuilder UseLoggingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<LoggingMiddleware>();
        }
    }
}

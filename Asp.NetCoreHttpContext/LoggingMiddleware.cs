namespace Asp.NetCoreHttpContext
{
    public class LoggingMiddleware
    {
        RequestDelegate _next;
        public LoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var httpRequesteHeaders = context.Request.Headers;
            var httpRequestPath = context.Request.Path;
            var httpRequestBody = context.Request.Body;
            var httpRequestQuery = context.Request.Query;
            var httpRequestCookies = context.Request.Cookies;
            await _next(context);


            Console.WriteLine("======>Request Start<======");
            Console.WriteLine("Request Headers:" + httpRequesteHeaders);
            Console.WriteLine($"Request Path: {httpRequestPath}");
            Console.WriteLine("Request Body: " + httpRequestBody);
            Console.WriteLine("Request Query: " + httpRequestQuery);
            Console.WriteLine("Request Cookies: " + httpRequestBody);
        }
    }
}

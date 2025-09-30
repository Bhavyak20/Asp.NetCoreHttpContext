using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace Asp.NetCoreHttpContext
{
    public class HttpContextMiddleware
    {
        //private readonly
            RequestDelegate _next;

        public HttpContextMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            //var httpContextHeaders = context.Request.Headers;
            //var httpRequestBody = context.Request.Body;
            //var httpContextPath = context.Request.Path;
            //var httpContextQueryString = context.Request.QueryString; // ✅ correct

            //Console.WriteLine("==========Request headers =================");
            //Console.WriteLine($"Headers : {httpContextHeaders}");
            //Console.WriteLine($"Body    : {httpRequestBody}");
            //Console.WriteLine($"Path    : {httpContextPath}");
            //Console.WriteLine($"Query   : {httpContextQueryString}");
            //Console.WriteLine("=====================================");

            context.Response.OnStarting(() =>
            {
                Console.WriteLine("==========Response headers starts===========");
                context.Response.Headers["X-demo-Response"] = "This came from server";
                context.Response.Headers["X-demo-statusCode"] = "Successfull";
                Console.WriteLine("===========Response headers Eds======");

                return Task.CompletedTask;
            });

            await _next(context);

        }
    }
}

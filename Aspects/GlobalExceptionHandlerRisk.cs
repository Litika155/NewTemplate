using Microsoft.AspNetCore.Diagnostics;

namespace NewTemplate.Aspects
{
    public class GlobalExceptionHandlerRisk
    {
        public static void Configure(IApplicationBuilder app)
        {
            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async context =>
                {
                    var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
                    var exception = exceptionHandlerPathFeature?.Error;

                    context.Response.ContentType = "application/json";
                    context.Response.StatusCode = 500;

                    await context.Response.WriteAsync(new
                    {
                        error = exception?.Message,
                        stackTrace = exception?.StackTrace
                    }.ToString()!);
                });
            });
        }
    }
}



namespace Microsoft.AspNetCore.Builder;

public static class ApplicationBuilderExtensions
{
    public static void ConfigureApiApplication(this WebApplication app)
    {
        app.UseMiddlewares();
        
        if (app.Environment.IsDevelopment())
            app.ConfigureSwagger();

        app.ConfigureSwagger();
        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapHealthChecks("/health");
        app.MapControllers();
    }

    private static IApplicationBuilder UseMiddlewares(this IApplicationBuilder app)
    {
        return app.UseMiddleware<CorrelationIdMiddleware>()
                  .UseMiddleware<ExceptionHandlingMiddleware>();
    }

    public static IApplicationBuilder ConfigureSwagger(this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Tax Calculator API v1");
            options.RoutePrefix = string.Empty; 
        });

        return app;
    }
}

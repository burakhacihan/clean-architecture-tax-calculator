namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static void ConfigureApiServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddControllers();
        builder.Services.AddHealthChecks();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.ConfigureSwagger();

        builder.Services.AddApplication();
        builder.Services.AddInfrastructure();
    }

    public static void ConfigureSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new()
            {
                Title = "Tax Calculator API",
                Version = "v1",
                Description = "A simplified tax calculation API supporting fixed, flat-rate, and progressive tax rules per country with Clean Architecture principles.",
            });

            options.ExampleFilters();
            
            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
                options.IncludeXmlComments(xmlPath);
        });

        services.AddSwaggerExamplesFromAssemblyOf<Program>();
    }
}

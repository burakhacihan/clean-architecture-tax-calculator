using Microsoft.Extensions.DependencyInjection;
using TaxCalculator.Domain.Interfaces;
using TaxCalculator.Infrastructure.Persistence;
using TaxCalculator.Infrastructure.Services;

namespace TaxCalculator.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ICountryTaxRuleRepository, InMemoryCountryTaxRuleRepository>();
        services.AddTransient<ITaxCreditService, NullTaxCreditService>();
        services.AddTransient<IExternalTaxRuleProvider, NullExternalTaxRuleProvider>();

        return services;
    }
}
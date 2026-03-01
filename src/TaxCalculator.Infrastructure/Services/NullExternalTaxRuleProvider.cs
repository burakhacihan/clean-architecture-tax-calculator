using TaxCalculator.Domain.Entities;
using TaxCalculator.Domain.Interfaces;
using TaxCalculator.Domain.ValueObjects;

namespace TaxCalculator.Infrastructure.Services;

/// <summary>
/// No implementation. Always returns null, meaning no external fallback is available.
/// Replace with real provider implementation when ready.
/// </summary>
public sealed class NullExternalTaxRuleProvider : IExternalTaxRuleProvider
{
    public Task<CountryTaxRule?> GetRuleAsync(CountryCode countryCode, CancellationToken cancellationToken = default) => Task.FromResult<CountryTaxRule?>(null);
}
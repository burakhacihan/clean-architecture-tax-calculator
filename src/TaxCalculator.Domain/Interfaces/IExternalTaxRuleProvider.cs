using TaxCalculator.Domain.Entities;
using TaxCalculator.Domain.ValueObjects;

namespace TaxCalculator.Domain.Interfaces;

/// <summary>
/// Interface for external tax rule providers. This allows for fetching tax rules from sources outside of our primary repository, such as third-party APIs or fallback data sources.
/// </summary>
public interface IExternalTaxRuleProvider
{
    /// <summary>
    /// Fetches the tax rule for a given country code from an external source. If the rule is not found, it should return null. 
    /// </summary>
    Task<CountryTaxRule?> GetRuleAsync(CountryCode countryCode, CancellationToken cancellationToken = default);
}
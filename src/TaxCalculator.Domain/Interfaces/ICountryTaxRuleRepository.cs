using TaxCalculator.Domain.Entities;
using TaxCalculator.Domain.ValueObjects;

namespace TaxCalculator.Domain.Interfaces;

public interface ICountryTaxRuleRepository
{
    /// <summary>
    /// Retrieves tax rule for the given country code.
    /// </summary>
    /// <param name="countryCode">The country code for which to retrieve the tax rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tax rule for the specified country, or null if not found.</returns>
    Task<CountryTaxRule?> GetByCountryCodeAsync(CountryCode countryCode, CancellationToken cancellationToken = default);

    /// <summary>
    /// Inserts or updates the tax rule for a country. If a rule for the country already exists, it will be replaced.
    /// </summary>
    /// <param name="rule">The tax rule to insert or update.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpsertAsync(CountryTaxRule rule, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all country tax rules.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of all country tax rules.</returns>
    Task<IReadOnlyList<CountryTaxRule>> GetAllAsync(CancellationToken cancellationToken = default);
}
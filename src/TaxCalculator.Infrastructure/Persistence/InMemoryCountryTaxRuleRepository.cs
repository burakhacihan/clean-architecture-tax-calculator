using System.Collections.Concurrent;
using TaxCalculator.Domain.Entities;
using TaxCalculator.Domain.Interfaces;
using TaxCalculator.Domain.ValueObjects;

namespace TaxCalculator.Infrastructure.Persistence;

/// <summary>
/// An in-memory implementation of the ICountryTaxRuleRepository for testing and development purposes.
/// </summary>
public sealed class InMemoryCountryTaxRuleRepository : ICountryTaxRuleRepository
{
    private readonly ConcurrentDictionary<string, CountryTaxRule> _store = new();

    /// <summary>
    /// Retrieves a CountryTaxRule by its country code. Returns null if no rule exists for the given country code.
    /// </summary>
    /// <param name="countryCode">The country code to search for.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The CountryTaxRule if found; otherwise, null.</returns>
    public Task<CountryTaxRule?> GetByCountryCodeAsync(CountryCode countryCode, CancellationToken cancellationToken = default)
    {
        _store.TryGetValue(countryCode, out var rule);
        return Task.FromResult(rule);
    }

    /// <summary>
    /// Inserts a new CountryTaxRule or updates an existing one based on the country code. If a rule with the same country code already exists, it will be replaced with the new rule.
    /// </summary>
    /// <param name="rule">The CountryTaxRule to insert or update.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task UpsertAsync(CountryTaxRule rule, CancellationToken cancellationToken = default)
    {
        _store.AddOrUpdate(
            key: rule.CountryCode,
            addValue: rule,
            updateValueFactory: (_, _) => rule);

        return Task.CompletedTask;
    }

    /// <summary>
    /// Retrieves all CountryTaxRules from the repository. The returned list is a snapshot of the current state of the repository and is not affected by subsequent changes to the repository.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A task representing the asynchronous operation, containing a read-only list of all CountryTaxRules.</returns>
    public Task<IReadOnlyList<CountryTaxRule>> GetAllAsync(CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<CountryTaxRule>>([.. _store.Values]);
}
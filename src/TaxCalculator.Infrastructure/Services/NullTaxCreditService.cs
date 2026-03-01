using TaxCalculator.Domain.Interfaces;

namespace TaxCalculator.Infrastructure.Services;

/// <summary>
/// No implementation of ITaxCreditService.
/// Used until the real external credit service integration is available.
/// Replace this registration in DependencyInjection.cs when ready.
/// </summary>
public sealed class NullTaxCreditService : ITaxCreditService
{
    public Task<decimal> GetTotalCreditAsync(string? employeeId, CancellationToken cancellationToken = default)
        => Task.FromResult(0m);
}
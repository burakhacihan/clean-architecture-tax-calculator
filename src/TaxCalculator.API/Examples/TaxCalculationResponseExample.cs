using TaxCalculator.Application.TaxRules.Queries.CalculateTax;

namespace TaxCalculator.API.Examples;

/// <summary>
/// Provides an example of a TaxCalculationResponse for API documentation purposes.
/// </summary>
public sealed class TaxCalculationResponseExample : IExamplesProvider<TaxCalculationResponse>
{
    public TaxCalculationResponse GetExamples() => new(
        GrossSalary: 62_000,
        TaxableBase: 60_000,
        TotalTaxes: 30_000,
        NetSalary: 32_000,
        AppliedCredits: 0,
        Breakdown:
        [
            new("CommunityTax", "Fixed", 1_500),
            new("RadioTax",     "Fixed", 500),
            new("PensionTax",   "FlatRate", 12_000),
            new("IncomeTax",    "Progressive", 16_000)
        ]
    );
}
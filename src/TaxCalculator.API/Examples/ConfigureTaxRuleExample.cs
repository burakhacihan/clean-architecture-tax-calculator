using TaxCalculator.Application.TaxRules.Commands.ConfigureTaxRule;

namespace TaxCalculator.API.Examples;

/// <summary>
/// Provides an example of a ConfigureTaxRuleCommand for API documentation purposes.
/// </summary>
public sealed class ConfigureTaxRuleExample : IExamplesProvider<ConfigureTaxRuleCommand>
{
    public ConfigureTaxRuleCommand GetExamples() => new(
        CountryCode: "DE",
        TaxItems:
        [
            new("CommunityTax", "Fixed", FixedAmount: 1500, null, null),
            new("RadioTax", "Fixed", FixedAmount: 500,  null, null),
            new("PensionTax", "FlatRate", null, Rate: 0.20m, null),
            new("IncomeTax", "Progressive", null, null, Brackets:
            [
                new(UpperBound: 10_000, Rate: 0.00m),
                new(UpperBound: 30_000, Rate: 0.20m),
                new(UpperBound: null,   Rate: 0.40m)
            ])
        ]
    );
}
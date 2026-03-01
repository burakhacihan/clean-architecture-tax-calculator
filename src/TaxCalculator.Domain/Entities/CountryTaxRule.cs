using TaxCalculator.Domain.Common;
using TaxCalculator.Domain.Exceptions;
using TaxCalculator.Domain.ValueObjects;

namespace TaxCalculator.Domain.Entities;

public sealed class CountryTaxRule
{
    /// <summary>
    /// This property represent the country code for which tax rules are defined. It is used to identify the country and apply the correct tax calculation logic.
    /// </summary>
    public CountryCode CountryCode { get; }

    /// <summary>
    /// This property holds a list of tax items that define the different types of taxes applicable in the country.
    /// </summary>
    public IReadOnlyList<TaxItem> TaxItems { get; }

    /// <summary>
    /// Constructor for CountryTaxRule. It takes a country code and a list of tax items as parameters. It validates the input to ensure that there is at least one tax item and that there is only one progressive tax item allowed per country.
    /// </summary>
    /// <param name="countryCode">The country code for which tax rules are defined.</param>
    /// <param name="taxItems">The list of tax items applicable in the country.</param>
    /// <exception cref="DomainException">Thrown when the list of tax items is empty or when there is more than one progressive tax item.</exception>
    public CountryTaxRule(CountryCode countryCode, IReadOnlyList<TaxItem> taxItems)
    {
        Guard.AgainstEmpty(taxItems, nameof(taxItems));
        
        var progressiveCount = taxItems.Count(t => t.Type == Enums.TaxItemType.Progressive);
        if (progressiveCount > 1)
            throw new DomainException("Only one progressive tax item is allowed per country.");

        CountryCode = countryCode;
        TaxItems = taxItems;
    }

    /// <summary>
    /// This method calculates the tax based on the gross salary provided.
    /// </summary>
    /// <param name="grossSalary">The gross salary for which tax is to be calculated.</param>
    /// <returns>A DomainTaxCalculationResult containing the detailed tax calculation results.</returns>
    public DomainTaxCalculationResult Calculate(decimal grossSalary)
    {
        Guard.AgainstNegative(grossSalary, nameof(grossSalary));

        var fixedItems = TaxItems.Where(t => t.Type == Enums.TaxItemType.Fixed).ToList();
        var flatRateItems = TaxItems.Where(t => t.Type == Enums.TaxItemType.FlatRate).ToList();
        var progressiveItem = TaxItems.FirstOrDefault(t => t.Type == Enums.TaxItemType.Progressive);

        var fixedBreakdown = fixedItems
            .Select(item => new DomainTaxItemResult(item.Name, item.Type, item.Calculate(grossSalary)))
            .ToList();

        decimal totalFixed = fixedBreakdown.Sum(x => x.Amount);
        decimal taxableBase = Math.Max(0, grossSalary - totalFixed);

        var flatRateBreakdown = flatRateItems
            .Select(item => new DomainTaxItemResult(item.Name, item.Type, item.Calculate(taxableBase)))
            .ToList();

        var progressiveBreakdown = progressiveItem is not null
            ? new DomainTaxItemResult(progressiveItem.Name, progressiveItem.Type, progressiveItem.Calculate(taxableBase))
            : null;

        var allBreakdown = new List<DomainTaxItemResult>();
        allBreakdown.AddRange(fixedBreakdown);
        allBreakdown.AddRange(flatRateBreakdown);
        if (progressiveBreakdown is not null) allBreakdown.Add(progressiveBreakdown);

        decimal totalTaxes = allBreakdown.Sum(x => x.Amount);
        decimal netSalary = grossSalary - totalTaxes;

        return new DomainTaxCalculationResult(
            GrossSalary: grossSalary,
            TaxableBase: taxableBase,
            TotalTaxes: totalTaxes,
            NetSalary: netSalary,
            Breakdown: allBreakdown
        );
    }
}

/// <summary>
/// This record represents the result of a tax calculation, including the gross salary, taxable base, total taxes, net salary, and a breakdown of the tax items applied.
/// </summary>
/// <param name="GrossSalary">The gross salary for which tax is calculated.</param>
/// <param name="TaxableBase">The taxable base after deducting fixed taxes.</param>
/// <param name="TotalTaxes">The total amount of taxes calculated.</param>
/// <param name="NetSalary">The net salary after deducting all taxes.</param>
/// <param name="Breakdown">A detailed breakdown of each tax item applied.</param>
public sealed record DomainTaxCalculationResult(
    decimal GrossSalary,
    decimal TaxableBase,
    decimal TotalTaxes,
    decimal NetSalary,
    IReadOnlyList<DomainTaxItemResult> Breakdown
);

/// <summary>
/// This record represents the result of a single tax item calculation, including the name of the tax item, its type, and the amount calculated for that item.
/// </summary>
/// <param name="Name">The name of the tax item.</param>
/// <param name="Type">The type of the tax item.</param>
/// <param name="Amount">The amount calculated for the tax item.</param>
public sealed record DomainTaxItemResult(
    string Name,
    Enums.TaxItemType Type,
    decimal Amount
);
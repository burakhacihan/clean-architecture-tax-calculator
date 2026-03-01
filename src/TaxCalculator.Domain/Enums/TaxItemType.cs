namespace TaxCalculator.Domain.Enums;

/// <summary>
/// Represents the type of tax item, which can be fixed, flat rate, or progressive.
/// </summary>
public enum TaxItemType
{
    /// <summary>
    /// A fixed tax item has a constant amount regardless of the income or value it is applied to.
    /// </summary>
    Fixed,

    /// <summary>
    /// A flat rate tax item applies a constant percentage to the income or value it is applied to, regardless of the amount.
    /// </summary>
    FlatRate,

    /// <summary>
    /// A progressive tax item applies increasing rates as the income or value increases, meaning higher amounts are taxed at higher rates.
    /// </summary>
    Progressive
}
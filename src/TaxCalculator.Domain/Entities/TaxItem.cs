using TaxCalculator.Domain.Enums;
using TaxCalculator.Domain.ValueObjects;
using TaxCalculator.Domain.Exceptions;
using TaxCalculator.Domain.Common;

namespace TaxCalculator.Domain.Entities;

public sealed class TaxItem
{
    /// <summary>
    /// This property represents the name of the tax item.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// This property represents the type of the tax item, which can be Fixed, FlatRate, or Progressive.
    /// </summary>
    public TaxItemType Type { get; }

    /// <summary>
    /// This propert represent the fixed amount.
    /// </summary>
    public decimal? FixedAmount { get; }

    /// <summary>
    /// This property represent the rate for flat rate tax items.
    /// </summary>
    public decimal? Rate { get; }

    /// <summary>
    /// This property holds a list of tax brackets for progressive tax items.
    /// </summary>
    public IReadOnlyList<TaxBracket>? Brackets { get; }

    private TaxItem(string name, TaxItemType type,
        decimal? fixedAmount, decimal? rate, IReadOnlyList<TaxBracket>? brackets)
    {
        Name = name;
        Type = type;
        FixedAmount = fixedAmount;
        Rate = rate;
        Brackets = brackets;
    }

    /// <summary>
    /// This static factory method creates a fixed tax item.
    /// </summary>
    /// <param name="name">The name of the tax item.</param>
    /// <param name="amount">The fixed amount for the tax item.</param>
    /// <returns>A new instance of a fixed TaxItem.</returns>
    public static TaxItem CreateFixed(string name, decimal amount)
    {
        Guard.AgainstNegativeOrZero(amount, nameof(amount));

        return new TaxItem(name, TaxItemType.Fixed, amount, null, null);
    }

    /// <summary>
    /// This static factory method creates a flat rate tax item. 
    /// </summary>
    /// <param name="name">The name of the tax item.</param>
    /// <param name="rate">The rate for the flat rate tax item.</param>
    /// <returns>A new instance of a flat rate TaxItem.</returns>
    public static TaxItem CreateFlatRate(string name, decimal rate)
    {
        Guard.AgainstOutOfRangeExclusive(rate, 0, 1, nameof(rate));

        return new TaxItem(name, TaxItemType.FlatRate, null, rate, null);
    }

    /// <summary>
    /// This static factory method creates a progressive tax item.
    /// </summary>
    /// <param name="name">The name of the tax item.</param>
    /// <param name="brackets">The list of tax brackets for the progressive tax item.</param>
    /// <returns>A new instance of a progressive TaxItem.</returns>
    /// <exception cref="DomainException">Thrown when the brackets are invalid.</exception>
    public static TaxItem CreateProgressive(string name, IReadOnlyList<TaxBracket> brackets)
    {
        if (brackets == null || brackets.Count == 0)
            throw new DomainException("Progressive tax must have at least one bracket.");

        if (brackets[^1].UpperBound.HasValue)
            throw new DomainException("The last progressive tax bracket must have no upper bound (null).");

        var nullBoundCount = brackets.Count(b => !b.UpperBound.HasValue);
        if (nullBoundCount != 1)
            throw new DomainException("Exactly one bracket must have a null upper bound, and it must be the last one.");

        return new TaxItem(name, TaxItemType.Progressive, null, null, brackets);
    }

    /// <summary>
    /// This method calculates the tax for the given taxable base.
    /// </summary>
    /// <param name="taxableBase">The base amount to calculate the tax on.</param>
    /// <returns>The calculated tax amount.</returns>
    public decimal Calculate(decimal taxableBase)
    {
        return Type switch
        {
            TaxItemType.Fixed => FixedAmount!.Value,
            TaxItemType.FlatRate => taxableBase * Rate!.Value,
            TaxItemType.Progressive => CalculateProgressive(taxableBase),
            _ => throw new DomainException($"Unknown tax type: {Type}")
        };
    }

    private decimal CalculateProgressive(decimal taxableBase)
    {
        decimal total = 0;
        decimal previousBound = 0;

        foreach (var bracket in Brackets!)
        {
            decimal upperBound = bracket.UpperBound ?? taxableBase;
            decimal bracketFloor = Math.Min(previousBound, taxableBase);
            decimal bracketCeiling = Math.Min(upperBound, taxableBase);

            if (bracketCeiling <= bracketFloor) break;

            decimal taxableInBracket = bracketCeiling - bracketFloor;
            total += taxableInBracket * bracket.Rate;

            previousBound = upperBound;

            if (previousBound >= taxableBase) break;
        }

        return total;
    }
}
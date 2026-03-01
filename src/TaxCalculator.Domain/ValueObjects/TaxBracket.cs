using TaxCalculator.Domain.Common;

namespace TaxCalculator.Domain.ValueObjects;

/// <summary>
/// Represents a tax bracket with an upper bound and a tax rate.
/// </summary>
public sealed record TaxBracket
{
    /// <summary>
    /// The upper bound of the tax bracket. If null, it represents an unlimited upper bound.
    /// </summary>
    public decimal? UpperBound { get; }

    /// <summary>
    /// The tax rate for this bracket, expressed as a decimal.
    /// </summary>
    public decimal Rate { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="TaxBracket"/> record.
    /// </summary>
    /// <param name="upperBound">The upper bound of the tax bracket. If null, it represents an unlimited upper bound.</param>
    /// <param name="rate">The tax rate for this bracket, expressed as a decimal.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the upper bound is not positive or the rate is out of range.</exception>
    public TaxBracket(decimal? upperBound, decimal rate)
    {
        Guard.AgainstOutOfRange(rate, 0, 1, nameof(rate));

        if (upperBound.HasValue && upperBound.Value <= 0)
            throw new ArgumentOutOfRangeException(nameof(upperBound), "Upper bound must be positive.");

        UpperBound = upperBound;
        Rate = rate;
    }
}
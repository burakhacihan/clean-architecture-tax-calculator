using TaxCalculator.Domain.Exceptions;

namespace TaxCalculator.Domain.ValueObjects;

/// <summary>
/// Represents a country code, typically in ISO 3166-1 alpha-2 or alpha-3 format.
/// </summary>
public sealed record CountryCode
{
    /// <summary>
    /// Gets the country code value, which is stored in uppercase format.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CountryCode"/> record with the specified value.
    /// </summary>
    /// <param name="value">The country code value.</param>
    /// <exception cref="DomainException">Thrown when the country code is invalid.</exception>
    public CountryCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Country code cannot be empty.");

        if (value.Length is < 2 or > 3)
            throw new DomainException("Country code must be 2 or 3 characters.");

        if (!value.All(char.IsLetter))
            throw new DomainException("Country code must contain only letters.");

        Value = value.ToUpperInvariant();
    }

    /// <summary>
    /// Defines an implicit conversion from <see cref="CountryCode"/> to <see cref="string"/> and vice versa.
    /// </summary>
    /// <param name="code">The <see cref="CountryCode"/> instance to convert.</param>
    public static implicit operator string(CountryCode code) => code.Value;

    /// <summary>
    /// Defines an implicit conversion from <see cref="string"/> to <see cref="CountryCode"/>.
    /// </summary>
    /// <param name="value">The string value to convert.</param>
    public static implicit operator CountryCode(string value) => new(value);
    
    /// <summary>
    /// Returns a string that represents the current object, which is the country code value.
    /// </summary>
    /// <returns>The country code value as a string.</returns>
    public override string ToString() => Value;
}
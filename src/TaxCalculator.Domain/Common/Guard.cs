using TaxCalculator.Domain.Exceptions;

namespace TaxCalculator.Domain.Common;

/// <summary>
/// A static class that provides guard methods to validate input parameters and throw domain exceptions when validation fails.
/// </summary>
public static class Guard
{
    /// <summary>
    /// Validates that a decimal value is positive (greater than zero). If the value is zero or negative, it throws a DomainException with a message indicating the field name and the invalid value.
    /// </summary>
    /// <param name="value">The decimal value to validate.</param>
    /// <param name="fieldName">The name of the field being validated.</param>
    /// <exception cref="DomainException">Thrown when the value is zero or negative.</exception>
    public static void AgainstNegativeOrZero(decimal value, string fieldName)
    {
        if (value <= 0)
            throw new DomainException($"{fieldName} must be positive. Got: {value}");
    }

    /// <summary>
    /// Validates that a decimal value is not negative (greater than or equal to zero). If the value is negative, it throws a DomainException with a message indicating the field name and the invalid value.
    /// </summary>
    /// <param name="value">The decimal value to validate.</param>
    /// <param name="fieldName">The name of the field being validated.</param>
    /// <exception cref="DomainException">Thrown when the value is negative.</exception>
    public static void AgainstNegative(decimal value, string fieldName)
    {
        if (value < 0)
            throw new DomainException($"{fieldName} cannot be negative.");
    }

    /// <summary>
    /// Validates that a decimal value is within a specified range (inclusive). If the value is outside the range, it throws a DomainException with a message indicating the field name, the valid range, and the invalid value.
    /// </summary>
    /// <param name="value">The decimal value to validate.</param>
    /// <param name="min">The minimum allowed value.</param>
    /// <param name="max">The maximum allowed value.</param>
    /// <param name="fieldName">The name of the field being validated.</param>
    /// <exception cref="DomainException">Thrown when the value is outside the specified range.</exception>
    public static void AgainstOutOfRange(decimal value, decimal min, decimal max, string fieldName)
    {
        if (value < min || value > max)
            throw new DomainException($"{fieldName} must be between {min} and {max}. Got: {value}");
    }

    /// <summary>
    /// Validates that a decimal value is within a specified range (exclusive). If the value is outside the range, it throws a DomainException with a message indicating the field name, the valid range, and the invalid value.
    /// </summary>
    /// <param name="value">The decimal value to validate.</param>
    /// <param name="min">The minimum allowed value.</param>
    /// <param name="max">The maximum allowed value.</param>
    /// <param name="fieldName">The name of the field being validated.</param>
    /// <exception cref="DomainException">Thrown when the value is outside the specified range.</exception>
    public static void AgainstOutOfRangeExclusive(decimal value, decimal min, decimal max, string fieldName)
    {
        if (value <= min || value >= max)
            throw new DomainException($"{fieldName} must be between {min} and {max} (exclusive). Got: {value}");
    }

    /// <summary>
    /// Validates that a list is not null and contains at least one element. If the list is null or empty, it throws a DomainException with a message indicating the field name.
    /// </summary>
    /// <typeparam name="T">The type of elements in the list.</typeparam>
    /// <param name="list">The list to validate.</param>
    /// <param name="fieldName">The name of the field being validated.</param>
    /// <exception cref="DomainException">Thrown when the list is null or empty.</exception>
    public static void AgainstEmpty<T>(IReadOnlyList<T> list, string fieldName)
    {
        if (list == null || list.Count == 0)
            throw new DomainException($"{fieldName} cannot be empty.");
    }
}

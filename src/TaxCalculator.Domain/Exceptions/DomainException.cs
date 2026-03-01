namespace TaxCalculator.Domain.Exceptions;

/// <summary>
/// Base exception for domain errors.
/// </summary>
/// <param name="message">The error message that explains the reason for the exception.</param>
public class DomainException(string message) : Exception(message)
{
}
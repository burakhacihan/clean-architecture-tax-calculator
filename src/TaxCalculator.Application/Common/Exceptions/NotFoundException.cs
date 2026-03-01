namespace TaxCalculator.Application.Common.Exceptions;

/// <summary>
/// Exception thrown when an entity is not found in the database.
/// </summary>
/// <param name="entity">The name of the entity that was not found.</param>
/// <param name="key">The key of the entity that was not found.</param>
public class NotFoundException(string entity, string key) : Exception($"{entity} with key '{key}' was not found.")
{
}
namespace TaxCalculator.Domain.Interfaces;

/// <summary>
/// Service for calculating applicable tax credits for an employee.
/// </summary>
public interface ITaxCreditService
{
    /// <summary>
    /// Retrieves the total tax credit amount for a given employee. 
    /// </summary>
    Task<decimal> GetTotalCreditAsync(string? employeeId, CancellationToken cancellationToken = default);
}
using FluentValidation;
using MediatR;
using TaxCalculator.Domain.ValueObjects;

namespace TaxCalculator.Application.TaxRules.Queries.CalculateTax;

public sealed record CalculateTaxQuery(
    CountryCode CountryCode,
    decimal GrossSalary,
    string? EmployeeId = null
) : IRequest<TaxCalculationResponse>;

public sealed record TaxCalculationResponse(
    decimal GrossSalary,
    decimal TaxableBase,
    decimal TotalTaxes,
    decimal AppliedCredits,
    decimal NetSalary,
    IReadOnlyList<TaxItemBreakdown> Breakdown
);

public sealed record TaxItemBreakdown(
    string Name,
    string Type,
    decimal Amount
);

/// <summary>
/// Validator for the CalculateTaxQuery ensuring that the country code is provided and the gross salary is non-negative.
/// </summary>
public sealed class CalculateTaxQueryValidator : AbstractValidator<CalculateTaxQuery>
{
    public CalculateTaxQueryValidator()
    {
        RuleFor(x => x.CountryCode)
            .NotEmpty().WithMessage("Country code is required.");

        RuleFor(x => x.GrossSalary)
            .GreaterThanOrEqualTo(0).WithMessage("Gross salary cannot be negative.");
    }
}
using MediatR;
using TaxCalculator.Application.Common.Exceptions;
using TaxCalculator.Domain.Interfaces;

namespace TaxCalculator.Application.TaxRules.Queries.CalculateTax;

/// <summary>
/// Handles the calculation of taxes based on the provided country code and gross salary. It retrieves the relevant tax rules from the repository or an external provider, applies any applicable tax credits, and returns a detailed breakdown of the tax calculation, including the net salary after taxes and credits.
/// </summary>
/// <param name="repository">The repository used to retrieve country tax rules.</param>
/// <param name="taxCreditService">The service used to calculate applicable tax credits.</param>
/// <param name="externalTaxRuleProvider">The provider used to fetch tax rules from external sources if not found in the repository.</param>
public sealed class CalculateTaxHandler(ICountryTaxRuleRepository repository, ITaxCreditService taxCreditService, IExternalTaxRuleProvider externalTaxRuleProvider) : IRequestHandler<CalculateTaxQuery, TaxCalculationResponse>
{
    private readonly ICountryTaxRuleRepository _repository = repository;
    private readonly ITaxCreditService _taxCreditService = taxCreditService;
    private readonly IExternalTaxRuleProvider _externalTaxRuleProvider = externalTaxRuleProvider;

    public async Task<TaxCalculationResponse> Handle(
        CalculateTaxQuery request,
        CancellationToken cancellationToken)
    {
        var rule = await _repository.GetByCountryCodeAsync(request.CountryCode, cancellationToken) ?? throw new NotFoundException("CountryTaxRule", request.CountryCode);

        rule ??= await _externalTaxRuleProvider.GetRuleAsync(request.CountryCode, cancellationToken);

        if (rule is null)
            throw new NotFoundException("CountryTaxRule", request.CountryCode);

        var result = rule.Calculate(request.GrossSalary);

        var credits = await _taxCreditService.GetTotalCreditAsync(request.EmployeeId, cancellationToken);
        var totalTaxesAfterCredits = Math.Max(0, result.TotalTaxes - credits);

        return new TaxCalculationResponse(
            GrossSalary: result.GrossSalary,
            TaxableBase: result.TaxableBase,
            TotalTaxes: result.TotalTaxes,
            AppliedCredits: credits,
            NetSalary: result.GrossSalary - totalTaxesAfterCredits,
            Breakdown: [.. result.Breakdown.Select(b => new TaxItemBreakdown(b.Name, b.Type.ToString(), b.Amount))]
        );
    }
}
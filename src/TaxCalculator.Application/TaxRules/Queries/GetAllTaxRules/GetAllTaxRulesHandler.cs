using MediatR;
using TaxCalculator.Domain.Interfaces;

namespace TaxCalculator.Application.TaxRules.Queries.GetAllTaxRules;

/// <summary>
/// Handler for the GetAllTaxRulesQuery which retrieves all tax rules from the repository and maps them to a response format.
/// </summary>
/// <param name="repository">The repository used to retrieve all country tax rules.</param>
public sealed class GetAllTaxRulesHandler(ICountryTaxRuleRepository repository)
        : IRequestHandler<GetAllTaxRulesQuery, IReadOnlyList<TaxRuleResponse>>
{
    private readonly ICountryTaxRuleRepository _repository = repository;

    public async Task<IReadOnlyList<TaxRuleResponse>> Handle(
        GetAllTaxRulesQuery request,
        CancellationToken cancellationToken)
    {
        var rules = await _repository.GetAllAsync(cancellationToken);

        return [.. rules.Select(rule => new TaxRuleResponse(
            CountryCode: rule.CountryCode.Value,
            TaxItems: [.. rule.TaxItems.Select(item => new TaxItemResponse(
                Name: item.Name,
                Type: item.Type.ToString(),
                FixedAmount: item.FixedAmount,
                Rate: item.Rate,
                Brackets: item.Brackets?
                    .Select(b => new TaxBracketResponse(b.UpperBound, b.Rate))
                    .ToList()
            ))]
        ))];
    }
}
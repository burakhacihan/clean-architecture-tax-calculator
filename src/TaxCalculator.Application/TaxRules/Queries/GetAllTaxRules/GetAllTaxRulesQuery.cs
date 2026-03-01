using MediatR;
using TaxCalculator.Domain.ValueObjects;

namespace TaxCalculator.Application.TaxRules.Queries.GetAllTaxRules;

public sealed record GetAllTaxRulesQuery : IRequest<IReadOnlyList<TaxRuleResponse>>;
public sealed record TaxRuleResponse(
    CountryCode CountryCode,
    IReadOnlyList<TaxItemResponse> TaxItems
);

public sealed record TaxItemResponse(
    string Name,
    string Type,
    decimal? FixedAmount,
    decimal? Rate,
    IReadOnlyList<TaxBracketResponse>? Brackets
);

public sealed record TaxBracketResponse(
    decimal? UpperBound,
    decimal Rate
);
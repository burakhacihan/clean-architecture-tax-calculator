using MediatR;
using TaxCalculator.Domain.Entities;
using TaxCalculator.Domain.Exceptions;
using TaxCalculator.Domain.Interfaces;
using TaxCalculator.Domain.ValueObjects;

namespace TaxCalculator.Application.TaxRules.Commands.ConfigureTaxRule;

/// <summary>
/// Handles the configuration of tax rules for a specific country. It processes the incoming command, maps the provided tax items to domain entities, and updates or inserts the tax rule in the repository accordingly.
/// </summary>
/// <param name="repository">The repository used to persist country tax rules.</param>
public sealed class ConfigureTaxRuleHandler(ICountryTaxRuleRepository repository) : IRequestHandler<ConfigureTaxRuleCommand>
{
    private readonly ICountryTaxRuleRepository _repository = repository;

    public async Task Handle(ConfigureTaxRuleCommand request, CancellationToken cancellationToken)
    {
        var taxItems = request.TaxItems
            .Select(MapTaxItem)
            .ToList();

        var rule = new CountryTaxRule(request.CountryCode, taxItems);

        await _repository.UpsertAsync(rule, cancellationToken);
    }

    private static TaxItem MapTaxItem(TaxItemDto dto) => dto.Type switch
    {
        "Fixed" => TaxItem.CreateFixed(dto.Name, dto.FixedAmount!.Value),
        "FlatRate" => TaxItem.CreateFlatRate(dto.Name, dto.Rate!.Value),
        "Progressive" => TaxItem.CreateProgressive(
            dto.Name,
            [.. dto.Brackets!.Select(b => new TaxBracket(b.UpperBound, b.Rate))]),
        _ => throw new DomainException($"Unknown tax item type: {dto.Type}")
    };
}
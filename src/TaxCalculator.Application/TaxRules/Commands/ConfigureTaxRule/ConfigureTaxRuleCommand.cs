using FluentValidation;
using MediatR;

namespace TaxCalculator.Application.TaxRules.Commands.ConfigureTaxRule;

public sealed record ConfigureTaxRuleCommand(
    string CountryCode,
    IReadOnlyList<TaxItemDto> TaxItems
) : IRequest;

public sealed record TaxItemDto(
    string Name,
    string Type,
    decimal? FixedAmount,
    decimal? Rate,
    IReadOnlyList<TaxBracketDto>? Brackets
);

public sealed record TaxBracketDto(
    decimal? UpperBound,
    decimal Rate
);

/// <summary>
/// Validator for the ConfigureTaxRuleCommand, ensuring that the command's properties meet the required criteria before processing.
/// </summary>
public sealed class ConfigureTaxRuleCommandValidator : AbstractValidator<ConfigureTaxRuleCommand>
{
    private static readonly HashSet<string> ValidTypes =
        ["Fixed", "FlatRate", "Progressive"];

    /// <summary>
    /// Initializes a new instance of the ConfigureTaxRuleCommandValidator class, setting up validation rules for the ConfigureTaxRuleCommand properties.
    /// </summary>
    public ConfigureTaxRuleCommandValidator()
    {
        RuleFor(x => x.CountryCode)
            .NotEmpty()
            .WithMessage("Country code is required.");

        RuleFor(x => x.TaxItems)
            .NotEmpty()
            .WithMessage("At least one tax item must be provided.");

        RuleForEach(x => x.TaxItems).ChildRules(item =>
        {
            item.RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Tax item name is required.");

            item.RuleFor(x => x.Type)
                .Must(t => ValidTypes.Contains(t))
                .WithMessage("Tax type must be one of: Fixed, FlatRate, Progressive.");

            item.When(x => x.Type == "Fixed", () =>
            {
                item.RuleFor(x => x.FixedAmount)
                    .NotNull().GreaterThan(0)
                    .WithMessage("Fixed amount must be a positive number.");
            });

            item.When(x => x.Type == "FlatRate", () =>
            {
                item.RuleFor(x => x.Rate)
                    .NotNull()
                    .InclusiveBetween(0.01m, 0.99m)
                    .WithMessage("FlatRate must be between 0.01 and 0.99.");
            });

            item.When(x => x.Type == "Progressive", () =>
            {
                item.RuleFor(x => x.Brackets)
                    .NotEmpty()
                    .WithMessage("Progressive tax must have at least one bracket.");
            });
        });
    }
}
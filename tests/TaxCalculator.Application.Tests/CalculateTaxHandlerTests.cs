using FluentAssertions;
using NSubstitute;
using TaxCalculator.Application.Common.Exceptions;
using TaxCalculator.Application.TaxRules.Queries.CalculateTax;
using TaxCalculator.Domain.Entities;
using TaxCalculator.Domain.Interfaces;
using TaxCalculator.Domain.ValueObjects;

namespace TaxCalculator.Application.Tests;

public sealed class CalculateTaxHandlerTests
{
    private readonly ICountryTaxRuleRepository _repository;
    private readonly ITaxCreditService _taxCreditService;
    private readonly IExternalTaxRuleProvider _externalTaxRuleProvider;
    private readonly CalculateTaxHandler _handler;

    public CalculateTaxHandlerTests()
    {
        _repository = Substitute.For<ICountryTaxRuleRepository>();
        _taxCreditService = Substitute.For<ITaxCreditService>();
        _externalTaxRuleProvider = Substitute.For<IExternalTaxRuleProvider>();
        _handler = new CalculateTaxHandler(_repository, _taxCreditService, _externalTaxRuleProvider);
    }

    [Fact]
    public async Task Handle_WhenCountryNotFound_ShouldThrowNotFoundException()
    {
        _repository
            .GetByCountryCodeAsync("XX", Arg.Any<CancellationToken>())
            .Returns((CountryTaxRule?)null);

        var query = new CalculateTaxQuery("XX", 50_000);

        var act = async () => await _handler.Handle(query, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("*XX*");
    }

    [Fact]
    public async Task Handle_WithValidQuery_ShouldReturnCorrectCalculation()
    {
        var brackets = new List<TaxBracket>
        {
            new(10_000, 0.00m),
            new(30_000, 0.20m),
            new(null,   0.40m)
        };

        var rule = new CountryTaxRule("DE",
        [
            TaxItem.CreateFixed("CommunityTax", 1_500),
            TaxItem.CreateFixed("RadioTax", 500),
            TaxItem.CreateFlatRate("PensionTax", 0.20m),
            TaxItem.CreateProgressive("IncomeTax", brackets)
        ]);

        _repository
            .GetByCountryCodeAsync("DE", Arg.Any<CancellationToken>())
            .Returns(rule);

        var query = new CalculateTaxQuery("DE", 62_000);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.GrossSalary.Should().Be(62_000);
        result.TaxableBase.Should().Be(60_000);
        result.TotalTaxes.Should().Be(30_000);
        result.NetSalary.Should().Be(32_000);
        result.Breakdown.Should().HaveCount(4);
    }

    [Fact]
    public async Task Handle_ShouldMapBreakdownTypeToString()
    {
        var rule = new CountryTaxRule("DE",
        [
            TaxItem.CreateFixed("FixedTax", 1_000)
        ]);

        _repository
            .GetByCountryCodeAsync("DE", Arg.Any<CancellationToken>())
            .Returns(rule);

        var result = await _handler.Handle(new CalculateTaxQuery("DE", 10_000), CancellationToken.None);

        result.Breakdown[0].Type.Should().Be("Fixed");
    }
}
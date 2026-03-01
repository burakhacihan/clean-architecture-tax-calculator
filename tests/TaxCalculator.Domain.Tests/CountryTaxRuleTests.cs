using FluentAssertions;
using TaxCalculator.Domain.Entities;
using TaxCalculator.Domain.Exceptions;
using TaxCalculator.Domain.ValueObjects;

namespace TaxCalculator.Domain.Tests;

public sealed class CountryTaxRuleTests
{
    [Fact]
    public void Constructor_WithEmptyCountryCode_ShouldThrowDomainException()
    {
        var taxItems = new List<TaxItem> { TaxItem.CreateFixed("Tax", 100) };

        var act = () => new CountryTaxRule("", taxItems);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WithNoTaxItems_ShouldThrowDomainException()
    {
        var act = () => new CountryTaxRule("DE", []);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WithMoreThanOneProgressiveTax_ShouldThrowDomainException()
    {
        var brackets = new List<TaxBracket> { new(null, 0.40m) };

        var taxItems = new List<TaxItem>
        {
            TaxItem.CreateProgressive("Tax1", brackets),
            TaxItem.CreateProgressive("Tax2", brackets)
        };

        var act = () => new CountryTaxRule("DE", taxItems);

        act.Should().Throw<DomainException>()
            .WithMessage("*one progressive*");
    }

    [Fact]
    public void Constructor_ShouldNormalizeCountryCodeToUpperCase()
    {
        var rule = new CountryTaxRule(new("de"), [TaxItem.CreateFixed("Tax", 100)]);

        rule.CountryCode.Value.Should().Be("DE");
    }

    [Fact]
    public void Calculate_WithCaseExample_ShouldReturnExpectedResult()
    {
        var brackets = new List<TaxBracket>
        {
            new(10_000, 0.00m),
            new(30_000, 0.20m),
            new(null,   0.40m)
        };

        var taxItems = new List<TaxItem>
        {
            TaxItem.CreateFixed("CommunityTax", 1_500),
            TaxItem.CreateFixed("RadioTax", 500),
            TaxItem.CreateFlatRate("PensionTax", 0.20m),
            TaxItem.CreateProgressive("IncomeTax", brackets)
        };

        var rule = new CountryTaxRule("DE", taxItems);

        var result = rule.Calculate(62_000);

        result.GrossSalary.Should().Be(62_000);
        result.TaxableBase.Should().Be(60_000);
        result.TotalTaxes.Should().Be(30_000);
        result.NetSalary.Should().Be(32_000);
    }

    [Fact]
    public void Calculate_WhenFixedTaxesExceedGross_TaxableBaseShouldBeZero()
    {
        var taxItems = new List<TaxItem>
        {
            TaxItem.CreateFixed("HugeTax", 99_999),
            TaxItem.CreateFlatRate("PensionTax", 0.20m)
        };

        var rule = new CountryTaxRule("DE", taxItems);

        var result = rule.Calculate(1_000);

        result.TaxableBase.Should().Be(0);
        result.NetSalary.Should().Be(1_000 - 99_999 - 0);
    }

    [Fact]
    public void Calculate_WithNegativeGrossSalary_ShouldThrowDomainException()
    {
        var rule = new CountryTaxRule("DE", [TaxItem.CreateFixed("Tax", 100)]);

        var act = () => rule.Calculate(-1);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Calculate_BreakdownShouldContainAllTaxItems()
    {
        var taxItems = new List<TaxItem>
        {
            TaxItem.CreateFixed("FixedTax", 1_000),
            TaxItem.CreateFlatRate("FlatTax", 0.10m)
        };

        var rule = new CountryTaxRule("DE", taxItems);
        var result = rule.Calculate(10_000);

        result.Breakdown.Should().HaveCount(2);
        result.Breakdown.Should().Contain(b => b.Name == "FixedTax" && b.Amount == 1_000);
        result.Breakdown.Should().Contain(b => b.Name == "FlatTax" && b.Amount == 900);
    }
}
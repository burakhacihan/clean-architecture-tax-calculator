using FluentAssertions;
using TaxCalculator.Domain.Entities;
using TaxCalculator.Domain.Exceptions;
using TaxCalculator.Domain.ValueObjects;

namespace TaxCalculator.Domain.Tests;

public sealed class TaxItemTests
{
    [Fact]
    public void CreateFixed_WithValidAmount_ShouldReturnFixedTaxItem()
    {
        var item = TaxItem.CreateFixed("CommunityTax", 1500);

        item.Name.Should().Be("CommunityTax");
        item.Type.Should().Be(Enums.TaxItemType.Fixed);
        item.FixedAmount.Should().Be(1500);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void CreateFixed_WithNonPositiveAmount_ShouldThrowDomainException(decimal amount)
    {
        var act = () => TaxItem.CreateFixed("Tax", amount);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Calculate_FixedTax_ShouldAlwaysReturnFixedAmount()
    {
        var item = TaxItem.CreateFixed("CommunityTax", 1500);

        item.Calculate(62_000).Should().Be(1500);
        item.Calculate(0).Should().Be(1500);
    }

    [Fact]
    public void CreateFlatRate_WithValidRate_ShouldReturnFlatRateTaxItem()
    {
        var item = TaxItem.CreateFlatRate("PensionTax", 0.20m);

        item.Rate.Should().Be(0.20m);
        item.Type.Should().Be(Enums.TaxItemType.FlatRate);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(1.5)]
    [InlineData(-0.1)]
    public void CreateFlatRate_WithInvalidRate_ShouldThrowDomainException(decimal rate)
    {
        var act = () => TaxItem.CreateFlatRate("Tax", rate);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Calculate_FlatRateTax_ShouldReturnPercentageOfTaxableBase()
    {
        var item = TaxItem.CreateFlatRate("PensionTax", 0.20m);

        item.Calculate(60_000).Should().Be(12_000);
    }

    [Fact]
    public void CreateProgressive_WithValidBrackets_ShouldReturnProgressiveTaxItem()
    {
        var brackets = new List<TaxBracket>
        {
            new(10_000, 0.00m),
            new(30_000, 0.20m),
            new(null,   0.40m)
        };

        var item = TaxItem.CreateProgressive("IncomeTax", brackets);

        item.Type.Should().Be(Enums.TaxItemType.Progressive);
        item.Brackets.Should().HaveCount(3);
    }

    [Fact]
    public void CreateProgressive_WhenLastBracketHasUpperBound_ShouldThrowDomainException()
    {
        var brackets = new List<TaxBracket>
        {
            new(10_000, 0.20m),
            new(30_000, 0.40m)
        };

        var act = () => TaxItem.CreateProgressive("IncomeTax", brackets);

        act.Should().Throw<DomainException>()
            .WithMessage("*last*");
    }

    [Fact]
    public void CreateProgressive_WithEmptyBrackets_ShouldThrowDomainException()
    {
        var act = () => TaxItem.CreateProgressive("IncomeTax", []);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Calculate_ProgressiveTax_ShouldApplyBracketsIncrementally()
    {
        var brackets = new List<TaxBracket>
        {
            new(10_000, 0.00m),
            new(30_000, 0.20m),
            new(null,   0.40m)
        };
        var item = TaxItem.CreateProgressive("IncomeTax", brackets);

        var result = item.Calculate(60_000);

        result.Should().Be(16_000);
    }

    [Fact]
    public void Calculate_ProgressiveTax_WhenTaxableBaseWithinFirstBracket_ShouldOnlyApplyFirstRate()
    {
        var brackets = new List<TaxBracket>
        {
            new(10_000, 0.00m),
            new(30_000, 0.20m),
            new(null,   0.40m)
        };
        var item = TaxItem.CreateProgressive("IncomeTax", brackets);

        var result = item.Calculate(5_000);

        result.Should().Be(0);
    }
}
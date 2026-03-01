using System.Net.Mime;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaxCalculator.API.Examples;
using TaxCalculator.Application.TaxRules.Commands.ConfigureTaxRule;
using TaxCalculator.Application.TaxRules.Queries.CalculateTax;
using TaxCalculator.Application.TaxRules.Queries.GetAllTaxRules;

namespace TaxCalculator.API.Controllers;

[ApiController]
[Route("api/tax")]
[Produces(MediaTypeNames.Application.Json)]
public sealed class TaxController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    /// <summary>
    /// Configures tax rules for a country. Replaces existing configuration if present.
    /// </summary>
    [HttpPost("rules")]
    [SwaggerRequestExample(typeof(ConfigureTaxRuleCommand), typeof(ConfigureTaxRuleExample))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConfigureTaxRule(
        [FromBody] ConfigureTaxRuleCommand command,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Calculates tax for a given country and gross salary.
    /// </summary>
    [HttpGet("calculate")]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(TaxCalculationResponseExample))]
    [ProducesResponseType(typeof(TaxCalculationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CalculateTax(
        [FromQuery] string countryCode,
        [FromQuery] decimal grossSalary,
        [FromQuery] string? employeeId,
        CancellationToken cancellationToken)
    {
        var query = new CalculateTaxQuery(countryCode, grossSalary, employeeId);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Returns all configured country tax rules.
    /// </summary>
    [HttpGet("rules")]
    [ProducesResponseType(typeof(IReadOnlyList<TaxRuleResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllTaxRules(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllTaxRulesQuery(), cancellationToken);
        return Ok(result);
    }
}
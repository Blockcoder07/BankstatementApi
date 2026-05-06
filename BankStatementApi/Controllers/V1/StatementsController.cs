using BankStatementApi.Application.Contracts;
using BankStatementApi.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankStatementApi.Controllers.V1;

[ApiController]
[Route("api/v1/statements")]
[Authorize]
[Produces("application/json")]
public sealed class StatementsController : ControllerBase
{
    private readonly IStatementService _statementService;
    private readonly ILogger<StatementsController> _logger;

    public StatementsController(IStatementService statementService, ILogger<StatementsController> logger)
    {
        _statementService = statementService;
        _logger = logger;
    }

    /// <summary>
    /// Returns a paginated bank statement with credit/debit summary for the given date range.
    /// </summary>
    [HttpGet("{accountId:guid}")]
    [ProducesResponseType(typeof(StatementResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStatement(
        [FromRoute] Guid accountId,
        [FromQuery] StatementQueryParameters query,
        CancellationToken cancellationToken)
    {
        if (!query.From.HasValue || !query.To.HasValue)
            return BadRequest(CreateProblem("Both 'from' and 'to' query parameters are required."));

        if (query.From.Value > query.To.Value)
            return BadRequest(CreateProblem("'from' date must be on or before 'to' date."));

        if ((query.To.Value - query.From.Value).TotalDays > 365)
            return BadRequest(CreateProblem("Date range cannot exceed 365 days."));

        _logger.LogInformation(
            "Statement request for {AccountId}, {From:yyyy-MM-dd} to {To:yyyy-MM-dd}, page {Page}",
            accountId, query.From.Value, query.To.Value, query.Page);

        var result = await _statementService.GetStatementAsync(
            accountId,
            query.From.Value,
            query.To.Value,
            query.Page,
            query.PageSize,
            cancellationToken);

        if (result is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Account not found",
                Detail = $"No active account found with ID '{accountId}'.",
                Instance = HttpContext.Request.Path
            });
        }

        return Ok(result);
    }

    private static ProblemDetails CreateProblem(string detail) => new()
    {
        Status = StatusCodes.Status400BadRequest,
        Title = "Invalid request",
        Detail = detail
    };
}

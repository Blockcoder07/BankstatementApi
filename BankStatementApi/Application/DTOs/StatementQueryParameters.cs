using System.ComponentModel.DataAnnotations;

namespace BankStatementApi.Application.DTOs;

public sealed class StatementQueryParameters
{
    [Required]
    public DateTime? From { get; init; }

    [Required]
    public DateTime? To { get; init; }

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 25;
}

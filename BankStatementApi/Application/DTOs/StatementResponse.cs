namespace BankStatementApi.Application.DTOs;

public class StatementResponse
{
    public Guid AccountId { get; init; }
    public string AccountNumber { get; init; } = string.Empty;
    public string HolderName { get; init; } = string.Empty;
    public DateTime FromDate { get; init; }
    public DateTime ToDate { get; init; }
    public decimal OpeningBalance { get; init; }
    public decimal ClosingBalance { get; init; }
    public CreditDebitSummary Summary { get; init; } = new();
    public PagedResult<TransactionDto> Transactions { get; init; } = new();
}

public class CreditDebitSummary
{
    public decimal TotalCredits { get; init; }
    public decimal TotalDebits { get; init; }
    public int CreditCount { get; init; }
    public int DebitCount { get; init; }
    public decimal NetAmount => TotalCredits - TotalDebits;
}

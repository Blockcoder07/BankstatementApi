namespace BankStatementApi.Application.DTOs;

public class TransactionDto
{
    public long TransactionId { get; init; }
    public DateTime Date { get; init; }
    public string Narration { get; init; } = string.Empty;
    public string ReferenceNumber { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Type { get; init; } = string.Empty;
    public decimal RunningBalance { get; init; }
}

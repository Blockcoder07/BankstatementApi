using BankStatementApi.Domain.Enums;

namespace BankStatementApi.Domain.Entities;

public sealed class Transaction
{
    public long TransactionId { get; set; }
    public Guid AccountId { get; set; }
    public DateTime TransactionDateUtc { get; set; }
    public decimal Amount { get; set; }
    public TransactionType TransactionType { get; set; }
    public string Narration { get; set; } = string.Empty;
    public string ReferenceNumber { get; set; } = string.Empty;
    public decimal RunningBalance { get; set; }

    public Account Account { get; set; } = null!;
}

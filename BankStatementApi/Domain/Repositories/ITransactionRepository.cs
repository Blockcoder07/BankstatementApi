using BankStatementApi.Domain.Entities;

namespace BankStatementApi.Domain.Repositories;

public interface ITransactionRepository
{
    Task<Account?> GetAccountAsync(Guid accountId, CancellationToken cancellationToken);

    Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetTransactionsAsync(
        Guid accountId,
        DateTime fromUtc,
        DateTime toUtc,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<TransactionSummary> GetTransactionSummaryAsync(
        Guid accountId,
        DateTime fromUtc,
        DateTime toUtc,
        CancellationToken cancellationToken);
}

public sealed record TransactionSummary(
    decimal TotalCredits,
    decimal TotalDebits,
    int CreditCount,
    int DebitCount);

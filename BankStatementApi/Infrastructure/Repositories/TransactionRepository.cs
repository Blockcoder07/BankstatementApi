using BankStatementApi.Domain.Entities;
using BankStatementApi.Domain.Enums;
using BankStatementApi.Domain.Repositories;
using BankStatementApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BankStatementApi.Infrastructure.Repositories;

internal sealed class TransactionRepository : ITransactionRepository
{
    private readonly BankDbContext _db;

    public TransactionRepository(BankDbContext db)
    {
        _db = db;
    }

    public async Task<Account?> GetAccountAsync(Guid accountId, CancellationToken cancellationToken)
    {
        return await _db.Accounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AccountId == accountId && a.IsActive, cancellationToken);
    }

    public async Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetTransactionsAsync(
        Guid accountId,
        DateTime fromUtc,
        DateTime toUtc,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var baseQuery = _db.Transactions
            .AsNoTracking()
            .Where(t => t.AccountId == accountId
                        && t.TransactionDateUtc >= fromUtc
                        && t.TransactionDateUtc <= toUtc);

        var totalCount = await baseQuery.CountAsync(cancellationToken);

        var items = await baseQuery
            .OrderByDescending(t => t.TransactionDateUtc)
            .ThenByDescending(t => t.TransactionId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<TransactionSummary> GetTransactionSummaryAsync(
        Guid accountId,
        DateTime fromUtc,
        DateTime toUtc,
        CancellationToken cancellationToken)
    {
        var summary = await _db.Transactions
            .AsNoTracking()
            .Where(t => t.AccountId == accountId
                        && t.TransactionDateUtc >= fromUtc
                        && t.TransactionDateUtc <= toUtc)
            .GroupBy(_ => 1) // single-pass aggregate to avoid two round trips
            .Select(g => new
            {
                TotalCredits = g.Where(t => t.TransactionType == TransactionType.Credit).Sum(t => t.Amount),
                TotalDebits = g.Where(t => t.TransactionType == TransactionType.Debit).Sum(t => t.Amount),
                CreditCount = g.Count(t => t.TransactionType == TransactionType.Credit),
                DebitCount = g.Count(t => t.TransactionType == TransactionType.Debit)
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (summary is null)
            return new TransactionSummary(0m, 0m, 0, 0);

        return new TransactionSummary(
            summary.TotalCredits,
            summary.TotalDebits,
            summary.CreditCount,
            summary.DebitCount);
    }
}

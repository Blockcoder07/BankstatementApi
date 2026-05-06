using BankStatementApi.Application.Contracts;
using BankStatementApi.Application.DTOs;
using BankStatementApi.Application.Mappings;
using BankStatementApi.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace BankStatementApi.Application.Services;

internal sealed class StatementService : IStatementService
{
    private readonly ITransactionRepository _repository;
    private readonly ILogger<StatementService> _logger;

    public StatementService(ITransactionRepository repository, ILogger<StatementService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<StatementResponse?> GetStatementAsync(
        Guid accountId,
        DateTime from,
        DateTime to,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var account = await _repository.GetAccountAsync(accountId, cancellationToken);
        if (account is null)
        {
            _logger.LogWarning("Statement requested for unknown or inactive account {AccountId}", accountId);
            return null;
        }

        var (items, totalCount) = await _repository.GetTransactionsAsync(accountId, from, to, page, pageSize, cancellationToken);
        var summary = await _repository.GetTransactionSummaryAsync(accountId, from, to, cancellationToken);

        _logger.LogInformation(
            "Returning {Count} transactions for {AccountId} ({From:yyyy-MM-dd} to {To:yyyy-MM-dd})",
            totalCount, accountId, from, to);

        return new StatementResponse
        {
            AccountId = account.AccountId,
            AccountNumber = MaskAccountNumber(account.AccountNumber),
            HolderName = account.HolderName,
            FromDate = from,
            ToDate = to,
            OpeningBalance = account.CurrentBalance - (summary.TotalCredits - summary.TotalDebits),
            ClosingBalance = account.CurrentBalance,
            Summary = new CreditDebitSummary
            {
                TotalCredits = summary.TotalCredits,
                TotalDebits = summary.TotalDebits,
                CreditCount = summary.CreditCount,
                DebitCount = summary.DebitCount
            },
            Transactions = new PagedResult<TransactionDto>
            {
                Items = items.ToDtoList(),
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            }
        };
    }

    // mask all but last 4 digits for PII compliance
    private static string MaskAccountNumber(string accountNumber)
    {
        if (accountNumber.Length <= 4)
            return accountNumber;

        return new string('X', accountNumber.Length - 4) + accountNumber[^4..];
    }
}

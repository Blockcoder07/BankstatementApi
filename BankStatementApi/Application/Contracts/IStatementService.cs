using BankStatementApi.Application.DTOs;

namespace BankStatementApi.Application.Contracts;

public interface IStatementService
{
    Task<StatementResponse?> GetStatementAsync(
        Guid accountId,
        DateTime from,
        DateTime to,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}

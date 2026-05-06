using BankStatementApi.Application.DTOs;
using BankStatementApi.Domain.Entities;

namespace BankStatementApi.Application.Mappings;

internal static class TransactionMappingExtensions
{
    public static TransactionDto ToDto(this Transaction entity)
    {
        return new TransactionDto
        {
            TransactionId = entity.TransactionId,
            Date = entity.TransactionDateUtc,
            Narration = entity.Narration,
            ReferenceNumber = entity.ReferenceNumber,
            Amount = entity.Amount,
            Type = entity.TransactionType.ToString(),
            RunningBalance = entity.RunningBalance
        };
    }

    public static IReadOnlyList<TransactionDto> ToDtoList(this IReadOnlyList<Transaction> entities)
    {
        return entities.Select(e => e.ToDto()).ToList().AsReadOnly();
    }
}

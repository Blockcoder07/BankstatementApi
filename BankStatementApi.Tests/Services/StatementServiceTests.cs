using BankStatementApi.Application.Services;
using BankStatementApi.Domain.Entities;
using BankStatementApi.Domain.Enums;
using BankStatementApi.Domain.Repositories;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace BankStatementApi.Tests.Services;

public sealed class StatementServiceTests
{
    private readonly Mock<ITransactionRepository> _repoMock;
    private readonly StatementService _sut;

    public StatementServiceTests()
    {
        _repoMock = new Mock<ITransactionRepository>();
        _sut = new StatementService(_repoMock.Object, NullLogger<StatementService>.Instance);
    }

    [Fact]
    public async Task GetStatement_HappyPath_ReturnsPaginatedResponseWithSummary()
    {
        var accountId = Guid.Parse("A1B2C3D4-E5F6-7890-ABCD-EF1234567890");
        var from = new DateTime(2026, 4, 1);
        var to = new DateTime(2026, 4, 30);

        var account = new Account
        {
            AccountId = accountId,
            AccountNumber = "4020001189765432",
            HolderName = "Vishak Kumar",
            Ifsc = "SBIN0005943",
            CurrentBalance = 142500.00m,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow.AddYears(-2)
        };

        var txns = new List<Transaction>
        {
            new()
            {
                TransactionId = 1001,
                AccountId = accountId,
                TransactionDateUtc = new DateTime(2026, 4, 22, 10, 5, 0),
                Amount = 25900m,
                TransactionType = TransactionType.Credit,
                Narration = "NEFT from Harsh Gupta",
                ReferenceNumber = "NEFT20260422100500A1",
                RunningBalance = 142500.00m
            },
            new()
            {
                TransactionId = 1002,
                AccountId = accountId,
                TransactionDateUtc = new DateTime(2026, 4, 5, 13, 42, 0),
                Amount = 2400m,
                TransactionType = TransactionType.Debit,
                Narration = "UPI/Swiggy/Order#88712",
                ReferenceNumber = "UPI20260405134200A1",
                RunningBalance = 140100.00m
            }
        };

        _repoMock.Setup(r => r.GetAccountAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        _repoMock.Setup(r => r.GetTransactionsAsync(accountId, from, to, 1, 25, It.IsAny<CancellationToken>()))
            .ReturnsAsync((txns.AsReadOnly() as IReadOnlyList<Transaction>, 2));

        _repoMock.Setup(r => r.GetTransactionSummaryAsync(accountId, from, to, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TransactionSummary(25900m, 2400m, 1, 1));

        var result = await _sut.GetStatementAsync(accountId, from, to, 1, 25, CancellationToken.None);

        result.Should().NotBeNull();
        result!.AccountId.Should().Be(accountId);
        result.HolderName.Should().Be("Vishak Kumar");
        result.AccountNumber.Should().Be("XXXXXXXXXXXX5432");

        result.Summary.TotalCredits.Should().Be(25900m);
        result.Summary.TotalDebits.Should().Be(2400m);
        result.Summary.CreditCount.Should().Be(1);
        result.Summary.DebitCount.Should().Be(1);

        result.Transactions.Items.Should().HaveCount(2);
        result.Transactions.TotalCount.Should().Be(2);
        result.Transactions.Page.Should().Be(1);
        result.Transactions.HasNextPage.Should().BeFalse();
    }

    [Fact]
    public async Task GetStatement_NoTransactionsInRange_ReturnsEmptyWithZeroSummary()
    {
        var accountId = Guid.Parse("B2C3D4E5-F6A7-8901-BCDE-F12345678901");
        var from = new DateTime(2026, 3, 1);
        var to = new DateTime(2026, 3, 31);

        _repoMock.Setup(r => r.GetAccountAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Account
            {
                AccountId = accountId,
                AccountNumber = "9180002367451289",
                HolderName = "Ankit Verma",
                Ifsc = "HDFC0001892",
                CurrentBalance = 78650.25m,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow.AddYears(-1)
            });

        _repoMock.Setup(r => r.GetTransactionsAsync(accountId, from, to, 1, 25, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Array.Empty<Transaction>() as IReadOnlyList<Transaction>, 0));

        _repoMock.Setup(r => r.GetTransactionSummaryAsync(accountId, from, to, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TransactionSummary(0m, 0m, 0, 0));

        var result = await _sut.GetStatementAsync(accountId, from, to, 1, 25, CancellationToken.None);

        result.Should().NotBeNull();
        result!.Summary.TotalCredits.Should().Be(0m);
        result.Summary.TotalDebits.Should().Be(0m);
        result.Summary.NetAmount.Should().Be(0m);
        result.Transactions.Items.Should().BeEmpty();
        result.Transactions.TotalCount.Should().Be(0);
        result.Transactions.TotalPages.Should().Be(0);
    }

    [Fact]
    public async Task GetStatement_AccountNotFound_ReturnsNull()
    {
        var fakeId = Guid.NewGuid();

        _repoMock.Setup(r => r.GetAccountAsync(fakeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Account?)null);

        var result = await _sut.GetStatementAsync(fakeId, DateTime.UtcNow.AddDays(-30), DateTime.UtcNow, 1, 25, CancellationToken.None);

        result.Should().BeNull();

        // should not even try to load transactions for a missing account
        _repoMock.Verify(
            r => r.GetTransactionsAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(),
                It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}

using BankStatementApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankStatementApi.Infrastructure.Persistence.EntityConfigurations;

internal sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");

        // composite PK to match the partitioned clustered index on SQL Server
        builder.HasKey(t => new { t.TransactionDateUtc, t.TransactionId });

        builder.Property(t => t.TransactionId)
            .UseIdentityColumn();

        builder.Property(t => t.TransactionDateUtc)
            .HasColumnType("datetime2(3)");

        builder.Property(t => t.Amount)
            .HasColumnType("decimal(18,2)");

        builder.Property(t => t.TransactionType)
            .HasColumnType("tinyint");

        builder.Property(t => t.Narration)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(t => t.ReferenceNumber)
            .HasMaxLength(40)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(t => t.RunningBalance)
            .HasColumnType("decimal(18,2)");

        builder.HasOne(t => t.Account)
            .WithMany(a => a.Transactions)
            .HasForeignKey(t => t.AccountId)
            .HasConstraintName("FK_Transactions_Account")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => new { t.AccountId, t.TransactionDateUtc })
            .HasDatabaseName("IX_Transactions_Account_Date");
    }
}

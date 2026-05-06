using BankStatementApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankStatementApi.Infrastructure.Persistence.EntityConfigurations;

internal sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");

        builder.HasKey(a => a.AccountId);

        builder.Property(a => a.AccountNumber)
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(a => a.HolderName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(a => a.Ifsc)
            .HasMaxLength(11)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(a => a.CurrentBalance)
            .HasColumnType("decimal(18,2)");

        builder.Property(a => a.CreatedAtUtc)
            .HasColumnType("datetime2(3)");

        builder.HasIndex(a => a.AccountNumber)
            .IsUnique()
            .HasDatabaseName("UQ_Accounts_Number");
    }
}

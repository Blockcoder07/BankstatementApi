-- Author: Vishal Kumar
-- Bank Statement API - Table definitions

USE [Crud];
GO

CREATE TABLE dbo.Accounts
(
    AccountId       UNIQUEIDENTIFIER    NOT NULL DEFAULT NEWSEQUENTIALID(),
    AccountNumber   VARCHAR(20)         NOT NULL,
    HolderName      NVARCHAR(200)       NOT NULL,
    Ifsc            VARCHAR(11)         NOT NULL,
    CurrentBalance  DECIMAL(18,2)       NOT NULL DEFAULT 0,
    IsActive        BIT                 NOT NULL DEFAULT 1,
    CreatedAtUtc    DATETIME2(3)        NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT PK_Accounts              PRIMARY KEY CLUSTERED (AccountId),
    CONSTRAINT UQ_Accounts_Number       UNIQUE (AccountNumber),
    CONSTRAINT CK_Accounts_Ifsc_Format  CHECK (Ifsc LIKE '[A-Z][A-Z][A-Z][A-Z]0[A-Z0-9][A-Z0-9][A-Z0-9][A-Z0-9][A-Z0-9][A-Z0-9]')
);
GO

CREATE TABLE dbo.Transactions
(
    TransactionId       BIGINT IDENTITY(1,1) NOT NULL,
    AccountId           UNIQUEIDENTIFIER     NOT NULL,
    TransactionDateUtc  DATETIME2(3)         NOT NULL,
    Amount              DECIMAL(18,2)        NOT NULL,
    TransactionType     TINYINT              NOT NULL,   -- 0=Credit, 1=Debit
    Narration           NVARCHAR(500)        NOT NULL,
    ReferenceNumber     VARCHAR(40)          NOT NULL,
    RunningBalance      DECIMAL(18,2)        NOT NULL,

    CONSTRAINT PK_Transactions
        PRIMARY KEY CLUSTERED (TransactionDateUtc, TransactionId)
        ON ps_TransactionDate(TransactionDateUtc),

    CONSTRAINT FK_Transactions_Account
        FOREIGN KEY (AccountId) REFERENCES dbo.Accounts(AccountId),

    CONSTRAINT CK_Transactions_Amount   CHECK (Amount > 0),
    CONSTRAINT CK_Transactions_Type     CHECK (TransactionType IN (0, 1))
);
GO

-- Author: Vishal Kumar
-- Bank Statement API - Indexes

USE [Crud];
GO

-- covering index for the main API query: account + date range
CREATE NONCLUSTERED INDEX IX_Transactions_Account_Date
    ON dbo.Transactions (AccountId, TransactionDateUtc)
    INCLUDE (Amount, TransactionType, Narration, ReferenceNumber, RunningBalance)
    ON ps_TransactionDate(TransactionDateUtc);
GO

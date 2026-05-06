-- Author: Vishal Kumar
-- Bank Statement API - Partition setup

USE [Crud];
GO

CREATE PARTITION FUNCTION pf_TransactionDate (DATETIME2(3))
AS RANGE RIGHT FOR VALUES (
    '2026-01-01', '2026-02-01', '2026-03-01', '2026-04-01',
    '2026-05-01', '2026-06-01', '2026-07-01', '2026-08-01',
    '2026-09-01', '2026-10-01', '2026-11-01', '2026-12-01'
);
GO

CREATE PARTITION SCHEME ps_TransactionDate
AS PARTITION pf_TransactionDate ALL TO ([PRIMARY]);
GO

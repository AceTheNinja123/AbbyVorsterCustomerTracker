IF DB_ID('AbbyVorsterCustomerTrackerDb') IS NULL
BEGIN
    CREATE DATABASE AbbyVorsterCustomerTrackerDb;
END
GO

USE AbbyVorsterCustomerTrackerDb;
GO

IF OBJECT_ID('dbo.Customers', 'U') IS NOT NULL
BEGIN
    DROP TABLE dbo.Customers;
END
GO

CREATE TABLE dbo.Customers
(
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Address NVARCHAR(500) NOT NULL,
    TelephoneNumber NVARCHAR(50) NULL,
    ContactPersonName NVARCHAR(200) NULL,
    ContactPersonEmail NVARCHAR(200) NULL,
    VatNumber NVARCHAR(100) NULL
);
GO

PRINT 'Database and Customers table created successfully.';

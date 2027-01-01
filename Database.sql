-- Student Management System | SQL Server
-- First try "Test connection" on the sign-in screen.
-- For a new installation, connect to Huzaifa\SQLEXPRESS in SSMS
-- with Windows Authentication and run this entire file.
-- Existing tables and data are left alone. Use demo passwords only.

USE [master];
GO

IF DB_ID(N'STUDENTMANAGEMENTSYSTEM') IS NULL
    EXEC(N'CREATE DATABASE [STUDENTMANAGEMENTSYSTEM]');
GO

USE [STUDENTMANAGEMENTSYSTEM];
GO

-- Stop if SSMS could not switch databases.
IF DB_NAME() <> N'STUDENTMANAGEMENTSYSTEM'
BEGIN
    PRINT 'Could not open STUDENTMANAGEMENTSYSTEM. Check your permissions.';
    RETURN;
END;

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        id       INT IDENTITY(1,1) PRIMARY KEY,
        [Name]   VARCHAR(50) NOT NULL,
        username VARCHAR(20) NOT NULL UNIQUE,
        gender   VARCHAR(20)   NOT NULL,
        email    VARCHAR(50) NOT NULL,
        pass     VARCHAR(50) NOT NULL
    );
END;

IF OBJECT_ID(N'dbo.StudentResults', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StudentResults
    (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        StudentName     VARCHAR(50)  NOT NULL,
        [Class]         VARCHAR(20)   NOT NULL,
        Semester        VARCHAR(20)   NOT NULL,
        Programming     INT           NOT NULL,
        Mathematics     INT           NOT NULL,
        DatabaseSub     INT           NOT NULL,
        English         INT           NOT NULL,
        PakistanStudies INT           NOT NULL,
        ObtainedMarks   INT           NOT NULL,
        TotalMarks      INT           NOT NULL,
        Percentage      FLOAT         NOT NULL,
        Grade           VARCHAR(5)    NOT NULL,
        Remarks         VARCHAR(50)   NOT NULL,
        UNIQUE (StudentName, [Class], Semester)
    );
END;

IF OBJECT_ID(N'dbo.StudentFees', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StudentFees
    (
        FeeID              INT IDENTITY(1,1) PRIMARY KEY,
        StudentName        VARCHAR(100) NOT NULL,
        Degree             VARCHAR(50) NOT NULL,
        Semester           VARCHAR(50) NOT NULL,
        FeeDate            DATE NOT NULL,
        TuitionFee         DECIMAL(10,2) NOT NULL,
        LabFee             DECIMAL(10,2) NOT NULL,
        TotalAfterDiscount DECIMAL(10,2) NOT NULL,
        TransportFee       DECIMAL(10,2) NOT NULL,
        OtherCharges       DECIMAL(10,2) NOT NULL,
        SubTotal           DECIMAL(10,2) NOT NULL,
        DiscountPercent    DECIMAL(5,2) NOT NULL,
        DiscountAmount     DECIMAL(10,2) NOT NULL,
        TaxPercent         DECIMAL(5,2) NOT NULL,
        TaxAmount          DECIMAL(10,2) NOT NULL,
        GrandTotal         DECIMAL(10,2) NOT NULL,
        LibraryFee         FLOAT NULL
    );
END;
GO

-- These checks return column headers only. No passwords or student data are shown.
IF DB_NAME() = N'STUDENTMANAGEMENTSYSTEM'
BEGIN
    SELECT @@SERVERNAME AS ServerName, DB_NAME() AS DatabaseName;
    SELECT TOP (0) id, [Name], username, gender, email, pass
    FROM dbo.Users;

    SELECT TOP (0) Id, StudentName, [Class], Semester, Programming, Mathematics,
        DatabaseSub, English, PakistanStudies, ObtainedMarks, TotalMarks,
        Percentage, Grade, Remarks
    FROM dbo.StudentResults;

    SELECT TOP (0) FeeID, StudentName, Degree, Semester, FeeDate, TuitionFee,
        LabFee, TotalAfterDiscount, TransportFee, OtherCharges, SubTotal,
        DiscountPercent, DiscountAmount, TaxPercent, TaxAmount, GrandTotal, LibraryFee
    FROM dbo.StudentFees;
END;

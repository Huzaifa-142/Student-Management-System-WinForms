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
        ID       INT IDENTITY(1,1) PRIMARY KEY,
        fullname NVARCHAR(150) NOT NULL,
        username NVARCHAR(100) NOT NULL UNIQUE,
        gender   NVARCHAR(25)  NOT NULL,
        email    NVARCHAR(254) NOT NULL,
        pass     NVARCHAR(255) NOT NULL
    );
END;

IF OBJECT_ID(N'dbo.StudentResults', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StudentResults
    (
        ResultID        INT IDENTITY(1,1) PRIMARY KEY,
        StudentName     NVARCHAR(150) NOT NULL,
        [Class]         NVARCHAR(30)  NOT NULL,
        Semester        INT           NOT NULL,
        Programming     DECIMAL(12,4) NOT NULL,
        Mathematics     DECIMAL(12,4) NOT NULL,
        DatabaseSub     DECIMAL(12,4) NOT NULL,
        English         DECIMAL(12,4) NOT NULL,
        PakistanStudies DECIMAL(12,4) NOT NULL,
        ObtainedMarks   DECIMAL(12,4) NOT NULL,
        TotalMarks      DECIMAL(12,4) NOT NULL,
        Percentage      DECIMAL(9,6)  NOT NULL,
        Grade           NVARCHAR(5)   NOT NULL,
        Remarks         NVARCHAR(25)  NOT NULL,
        UNIQUE (StudentName, [Class], Semester)
    );
END;
GO

-- These checks return column headers only. No passwords or student data are shown.
IF DB_NAME() = N'STUDENTMANAGEMENTSYSTEM'
BEGIN
    SELECT @@SERVERNAME AS ServerName, DB_NAME() AS DatabaseName;
    SELECT TOP (0) ID, fullname, username, gender, email, pass
    FROM dbo.Users;

    SELECT TOP (0) StudentName, [Class], Semester, Programming, Mathematics,
        DatabaseSub, English, PakistanStudies, ObtainedMarks, TotalMarks,
        Percentage, Grade, Remarks
    FROM dbo.StudentResults;
END;

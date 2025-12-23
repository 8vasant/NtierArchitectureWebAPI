CREATE TABLE [dbo].[Employee] (
    [EmployeeId]  INT             IDENTITY (1, 1) NOT NULL,
    [FirstName]   NVARCHAR (50)   NOT NULL,
    [LastName]    NVARCHAR (50)   NOT NULL,
    [Email]       NVARCHAR (100)  NOT NULL,
    [Phone]       NVARCHAR (20)   NULL,
    [Department]  NVARCHAR (50)   NOT NULL,
    [JobTitle]    NVARCHAR (50)   NOT NULL,
    [Salary]      DECIMAL (18, 2) NOT NULL,
    [DateOfBirth] DATE            NULL,
    [HireDate]    DATE            DEFAULT (getdate()) NOT NULL,
    [IsActive]    BIT             DEFAULT ((1)) NOT NULL,
    [CreatedAt]   DATETIME2 (7)   DEFAULT (sysutcdatetime()) NOT NULL,
    [UpdatedAt]   DATETIME2 (7)   NULL,
    PRIMARY KEY CLUSTERED ([EmployeeId] ASC),
    CHECK ([Salary]>=(0)),
    UNIQUE NONCLUSTERED ([Email] ASC)
);


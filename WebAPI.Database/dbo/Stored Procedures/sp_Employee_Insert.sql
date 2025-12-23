
CREATE   PROCEDURE dbo.sp_Employee_Insert
(
    @FirstName     NVARCHAR(50),
    @LastName      NVARCHAR(50),
    @Email         NVARCHAR(100),
    @Phone         NVARCHAR(20) = NULL,
    @Department    NVARCHAR(50),
    @JobTitle      NVARCHAR(50),
    @Salary        DECIMAL(18,2),
    @DateOfBirth   DATE = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        INSERT INTO dbo.Employee
        (
            FirstName, LastName, Email, Phone,
            Department, JobTitle, Salary, DateOfBirth
        )
        VALUES
        (
            @FirstName, @LastName, @Email, @Phone,
            @Department, @JobTitle, @Salary, @DateOfBirth
        );

        SELECT SCOPE_IDENTITY() AS EmployeeId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;

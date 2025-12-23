
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
CREATE   PROCEDURE dbo.sp_Employee_Update
(
    @EmployeeId    INT,
    @FirstName     NVARCHAR(50),
    @LastName      NVARCHAR(50),
    @Email         NVARCHAR(100),
    @Phone         NVARCHAR(20) = NULL,
    @Department    NVARCHAR(50),
    @JobTitle      NVARCHAR(50),
    @Salary        DECIMAL(18,2),
    @DateOfBirth   DATE = NULL,
    @IsActive      BIT
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Employee WHERE EmployeeId = @EmployeeId)
        BEGIN
             THROW 50001, 'Employee not found.', 1
        END

        UPDATE dbo.Employee
        SET
            FirstName   = @FirstName,
            LastName    = @LastName,
            Email       = @Email,
            Phone       = @Phone,
            Department  = @Department,
            JobTitle    = @JobTitle,
            Salary      = @Salary,
            DateOfBirth = @DateOfBirth,
            IsActive    = @IsActive
        WHERE EmployeeId = @EmployeeId;

        SELECT 'Employee updated successfully' AS Message;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;

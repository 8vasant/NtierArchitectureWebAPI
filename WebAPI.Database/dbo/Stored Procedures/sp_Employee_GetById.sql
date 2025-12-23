
-----------------------------------------------------------------------------------------------------------------------------------------

CREATE   PROCEDURE dbo.sp_Employee_GetById
(
    @EmployeeId INT
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT *
        FROM dbo.Employee
        WHERE EmployeeId = @EmployeeId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;

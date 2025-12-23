
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

CREATE   PROCEDURE dbo.sp_Employee_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT *
        FROM dbo.Employee
        WHERE IsActive = 1
        ORDER BY EmployeeId DESC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;

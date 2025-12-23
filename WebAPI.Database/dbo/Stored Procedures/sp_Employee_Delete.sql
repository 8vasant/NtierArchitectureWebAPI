----------------------------------------------------------------------------------------------------------------------------------------------------------------------


CREATE   PROCEDURE dbo.sp_Employee_Delete
(
    @EmployeeId INT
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
        SET IsActive = 0
        WHERE EmployeeId = @EmployeeId;

        SELECT 'Employee deleted successfully' AS Message;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;

use Week4;

CREATE PROCEDURE DeleteEmployee
    @EmployeeID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Employee WHERE EmployeeID = @EmployeeID)
    BEGIN
        DELETE FROM Employee WHERE EmployeeID = @EmployeeID;
        PRINT 'Record deleted successfully';
    END
    ELSE
    BEGIN
        PRINT 'No record found with the given EmployeeID';
    END
END;

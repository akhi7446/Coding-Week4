use Week4;

CREATE TABLE Employee (
    EmployeeID INT PRIMARY KEY,
    Name NVARCHAR(50),
    Exp INT,
    Salary INT,
    DepartmentName NVARCHAR(50)
);


CREATE PROCEDURE AddOrUpdateEmployee
    @EmployeeID INT,
    @Name NVARCHAR(50),
    @Exp INT,
    @Salary INT,
    @DepartmentName NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Employee WHERE EmployeeID = @EmployeeID)
    BEGIN
        UPDATE Employee
        SET Name = @Name,
            Exp = @Exp,
            Salary = @Salary,
            DepartmentName = @DepartmentName
        WHERE EmployeeID = @EmployeeID;

        PRINT 'Record updated successfully';
    END
    ELSE
    BEGIN
        INSERT INTO Employee (EmployeeID, Name, Exp, Salary, DepartmentName)
        VALUES (@EmployeeID, @Name, @Exp, @Salary, @DepartmentName);

        PRINT 'Record inserted successfully';
    END
END;


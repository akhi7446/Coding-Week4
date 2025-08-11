use Week4;

CREATE TABLE Employees1 (
    EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50),
    ReportingManager NVARCHAR(50),
    EmployeeType NVARCHAR(20)
);

CREATE TABLE ContractEmployees1 (
    EmployeeID INT PRIMARY KEY FOREIGN KEY REFERENCES Employees1(EmployeeID),
    ContractDate DATE,
    DurationMonths INT,
    Charges DECIMAL(18,2)
);

CREATE TABLE PayrollEmployees1 (
    EmployeeID INT PRIMARY KEY FOREIGN KEY REFERENCES Employees1(EmployeeID),
    JoiningDate DATE,
    ExperienceYears INT,
    BasicSalary DECIMAL(18,2),
    DA DECIMAL(18,2),
    HRA DECIMAL(18,2),
    PF DECIMAL(18,2),
    NetSalary DECIMAL(18,2)
);



INSERT INTO Employees1 (Name, ReportingManager, EmployeeType)
VALUES 
('John Smith', 'Michael Lee', 'Payroll'),
('Sarah Johnson', 'Emily Davis', 'Payroll'),
('Alex Brown', 'Robert White', 'Payroll');

INSERT INTO PayrollEmployees1 (EmployeeID, JoiningDate, ExperienceYears, BasicSalary, DA, HRA, PF, NetSalary)
VALUES
(1, '2010-03-15', 12, 55000, 5500, 4675, 6200, (55000 + 5500 + 4675 - 6200)),
(2, '2016-08-25', 8, 42000, 2940, 2730, 4100, (42000 + 2940 + 2730 - 4100)),
(3, '2019-07-10', 4, 35000, 665, 700, 1200, (35000 + 665 + 700 - 1200));


INSERT INTO Employees1 (Name, ReportingManager, EmployeeType)
VALUES
('David Wilson', 'Emily Davis', 'Contract'),
('Lisa Carter', 'Michael Lee', 'Contract');

INSERT INTO ContractEmployees1 (EmployeeID, ContractDate, DurationMonths, Charges)
VALUES
(4, '2024-01-01', 6, 18000),
(5, '2023-11-20', 12, 36000);
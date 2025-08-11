--Question 7
use Week4;

CREATE TABLE Worker (
    WORKER_ID INT PRIMARY KEY,
    FIRST_NAME CHAR(25) NOT NULL,
    LAST_NAME CHAR(25),
    SALARY INT CHECK (SALARY BETWEEN 10000 AND 25000),
    JOINING_DATE DATETIME,
    DEPARTMENT CHAR(25) CHECK (DEPARTMENT IN ('HR', 'Sales', 'Accts', 'IT'))
);
INSERT INTO Worker (WORKER_ID, FIRST_NAME, LAST_NAME, SALARY, JOINING_DATE, DEPARTMENT)
VALUES
(1, 'John',    'Doe',      15000, '2023-05-10', 'HR'),
(2, 'Alice',   'Smith',    22000, '2022-11-15', 'Sales'),
(3, 'Robert',  'Brown',    18000, '2021-07-01', 'Accts'),
(4, 'Emily',   'Davis',    25000, '2020-01-20', 'IT');

select * from Worker;

CREATE DATABASE EmployeeDB;
GO

USE EmployeeDB;
GO

CREATE TABLE Employees
(
    Id INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100),
    Department NVARCHAR(100)
);

INSERT INTO Employees (Name, Department)
VALUES
('John', 'IT'),
('David', 'HR'),
('Sarah', 'Finance');


INSERT INTO Employees (Name, Department)
VALUES
('Harshal', 'Admin');

select * from Employees

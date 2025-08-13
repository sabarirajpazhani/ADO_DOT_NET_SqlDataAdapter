create database Employee_Management_System;

use Employee_Management_System;

CREATE TABLE Departments (
    DeptID INT PRIMARY KEY IDENTITY(1,1),
    DeptName VARCHAR(30) NOT NULL
);

CREATE TABLE Employees (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Emp_Name VARCHAR(30) NOT NULL,
    Emp_Email VARCHAR(40) NOT NULL,
    DepartmentID INT FOREIGN KEY REFERENCES Departments(DeptID)
);


INSERT INTO Employees (Emp_Name, Emp_Email, DepartmentID) VALUES
('Ravi Kumar', 'ravi.kumar@example.com', 1),
('Anita Sharma', 'anita.sharma@example.com', 2),
('Suresh Mehta', 'suresh.mehta@example.com', 3),
('Priya Singh', 'priya.singh@example.com', 4),
('Vikram Patel', 'vikram.patel@example.com', 1),
('Neha Gupta', 'neha.gupta@example.com', 3),
('Manoj Reddy', 'manoj.reddy@example.com', 2),
('Deepa Nair', 'deepa.nair@example.com', 4),
('Kiran Das', 'kiran.das@example.com', 1),
('Aarti Joshi', 'aarti.joshi@example.com', 3);

INSERT INTO Departments (DeptName) VALUES
('Human Resources'),
('Finance'),
('IT'),
('Marketing');


select * from Employees;
select * from Departments;

select * from Customers;

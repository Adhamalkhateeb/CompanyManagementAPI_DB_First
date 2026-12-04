
CREATE DATABASE CompanyDB;
GO
USE CompanyDB;
GO


CREATE TABLE Departments 
(
	Id int IDENTITY PRIMARY KEY,
	Name nvarchar(100) NOT NULL,
	Description nvarchar(500) NULL
);

CREATE TABLE Employees 
(
	Id int IDENTITY PRIMARY KEY,
	Name nvarchar(100) NOT NULL,
	Email nvarchar(254) NOT NULL UNIQUE,
	Salary decimal(18,2) NOT NULL CHECK (Salary >= 0),
	DepartmentId int NOT NULL REFERENCES dbo.Departments(Id)
);

CREATE TABLE Users
(
	Id int IDENTITY PRIMARY KEY,
	Username nvarchar(100) NOT NULL UNIQUE,
	PasswordHash nvarchar(512) NOT NULL,
	Role nvarchar(20) NOT NULL CHECK (Role IN ('Admin','User'))
);

INSERT dbo.Departments (Name,Description) VALUES ('Engineering','Software development');
INSERT dbo.Departments (Name,Description) VALUES ('HR','Human resources');
INSERT dbo.Employees (Name,Email,Salary,DepartmentId) 
SELECT TOP(1) 'Adham','adham@example.test',12000,Id FROM dbo.Departments WHERE Name='Engineering' ORDER BY Id;

INSERT dbo.Users (Username,PasswordHash,Role) 
VALUES ('admin','AQAAAAIAAYagAAAAECeERuhiacTxEANbfEU/JNGZ9K1MhYaYgU+2sTjsH8HBu3bAxUwdMcO2Ete9pzXjYQ==','Admin');

INSERT dbo.Users (Username,PasswordHash,Role) 
VALUES ('user','AQAAAAIAAYagAAAAEHRS82QeqboJORcmd8s9C+nuii8dPwu/ktuDZA7w7Zh/BYIZWLf20rFu/GuI0DgUXQ==','User');


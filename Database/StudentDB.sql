-- UCLM College of Engineering
-- Student Information Management System

USE master;
GO

-- drop old database if it exists
IF DB_ID('StudentDB') IS NOT NULL
BEGIN
    ALTER DATABASE StudentDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE StudentDB;
END
GO

CREATE DATABASE StudentDB;
GO

USE StudentDB;
GO

-- users
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL,
    FullName NVARCHAR(100)
);

-- courses
CREATE TABLE Courses (
    CourseID INT IDENTITY(1,1) PRIMARY KEY,
    CourseCode NVARCHAR(20) NOT NULL UNIQUE,
    CourseName NVARCHAR(100) NOT NULL,
    Department NVARCHAR(100) DEFAULT 'College of Engineering'
);

-- students
CREATE TABLE Students (
    StudentID INT IDENTITY(1,1) PRIMARY KEY,
    StudentNo NVARCHAR(20) NOT NULL UNIQUE,
    FirstName NVARCHAR(50) NOT NULL,
    MiddleName NVARCHAR(50),
    LastName NVARCHAR(50) NOT NULL,
    Gender NVARCHAR(10) NOT NULL,
    Birthdate DATE NOT NULL,
    Address NVARCHAR(200),
    ContactNo NVARCHAR(20),
    Email NVARCHAR(100),
    CourseID INT NOT NULL FOREIGN KEY REFERENCES Courses(CourseID),
    YearLevel INT NOT NULL,
    Section NVARCHAR(10),
    SchoolYear NVARCHAR(20),
    Semester NVARCHAR(20),
    Status NVARCHAR(20) NOT NULL DEFAULT 'Enrolled',
    DateRegistered DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- sample data

INSERT INTO Users (Username, Password, FullName) VALUES ('admin', 'admin123', 'Administrator');

INSERT INTO Courses (CourseCode, CourseName, Department) VALUES
('BSCpE', 'Bachelor of Science in Computer Engineering', 'College of Engineering'),
('BSECE', 'Bachelor of Science in Electronics Engineering', 'College of Engineering'),
('BSEE', 'Bachelor of Science in Electrical Engineering', 'College of Engineering'),
('BSIE', 'Bachelor of Science in Industrial Engineering', 'College of Engineering'),
('BSME', 'Bachelor of Science in Mechanical Engineering', 'College of Engineering');

-- CourseID: 1 = BSCpE, 2 = BSECE, 3 = BSEE, 4 = BSIE, 5 = BSME
INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, Birthdate, Address, ContactNo, Email, CourseID, YearLevel, Section, SchoolYear, Semester, Status) VALUES
('2024-00001', 'Juan', 'Santos', 'Dela Cruz', 'Male', '2004-05-12', 'Pusok, Lapu-Lapu City', '09171234567', 'juan.delacruz@email.com', 1, 3, 'A', '2026-2027', '1st Semester', 'Enrolled'),
('2024-00002', 'Maria', 'Lopez', 'Reyes', 'Female', '2004-08-23', 'Basak, Mandaue City', '09181234567', 'maria.reyes@email.com', 1, 3, 'A', '2026-2027', '1st Semester', 'Enrolled'),
('2025-00003', 'Pedro', 'Garcia', 'Santos', 'Male', '2005-01-30', 'Gun-ob, Lapu-Lapu City', '09191234567', 'pedro.santos@email.com', 2, 2, 'B', '2026-2027', '1st Semester', 'Enrolled'),
('2026-00004', 'Ana', 'Cruz', 'Mendoza', 'Female', '2006-11-02', 'Banilad, Mandaue City', '09201234567', 'ana.mendoza@email.com', 3, 1, 'A', '2026-2027', '1st Semester', 'Enrolled'),
('2023-00005', 'Mark', 'Torres', 'Villanueva', 'Male', '2003-03-15', 'Maribago, Lapu-Lapu City', '09211234567', 'mark.v@email.com', 5, 4, 'C', '2026-2027', '1st Semester', 'Not Enrolled'),
('2025-00006', 'Kristine', 'Ramos', 'Bautista', 'Female', '2005-07-19', 'Subangdaku, Mandaue City', '09221234567', 'kristine.b@email.com', 4, 2, 'A', '2026-2027', '1st Semester', 'Enrolled'),
('2022-00007', 'Carlo', 'Diaz', 'Fernandez', 'Male', '2002-09-08', 'Agus, Lapu-Lapu City', '09231234567', 'carlo.f@email.com', 1, 5, 'A', '2026-2027', '1st Semester', 'Enrolled'),
('2024-00008', 'Jessa', 'Uy', 'Gonzales', 'Female', '2004-02-14', 'Centro, Mandaue City', '09241234567', 'jessa.g@email.com', 2, 3, 'B', '2026-2027', '1st Semester', 'Enrolled');
GO

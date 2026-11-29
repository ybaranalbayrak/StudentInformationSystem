-- =====================================================================
-- Student Information System - database setup script
--
-- Creates the database, the three tables and some sample data.
-- It is safe to run more than once: existing tables and data are left alone.
--
-- How to run: open this file in SQL Server Management Studio (SSMS) or in
-- Visual Studio (View > SQL Server Object Explorer > New Query) and execute it.
--
-- All names, numbers and e-mail addresses in the sample data are made up.
-- =====================================================================

USE master;
GO

IF DB_ID('StudentInformationSystem') IS NULL
    CREATE DATABASE StudentInformationSystem;
GO

USE StudentInformationSystem;
GO

-- ---------------------------------------------------------------------
-- Tables
-- ---------------------------------------------------------------------

IF OBJECT_ID('dbo.Students', 'U') IS NULL
CREATE TABLE dbo.Students (
    StudentID        INT IDENTITY(1,1) PRIMARY KEY,
    StudentNumber    NVARCHAR(20)  NOT NULL UNIQUE,
    FirstName        NVARCHAR(50)  NOT NULL,
    LastName         NVARCHAR(50)  NOT NULL,
    Department       NVARCHAR(100),
    Phone            NVARCHAR(20),
    Email            NVARCHAR(100),
    RegistrationDate DATE DEFAULT GETDATE()
);
GO

IF OBJECT_ID('dbo.Courses', 'U') IS NULL
CREATE TABLE dbo.Courses (
    CourseID   INT IDENTITY(1,1) PRIMARY KEY,
    CourseCode NVARCHAR(20)  NOT NULL UNIQUE,
    CourseName NVARCHAR(100) NOT NULL,
    Credits    INT NOT NULL,
    Semester   NVARCHAR(20)
);
GO

-- Link table: one student can take many courses, one course has many students.
-- The same student cannot be enrolled in the same course twice.
-- Deleting a student or a course also deletes the related enrollments.
IF OBJECT_ID('dbo.Enrollments', 'U') IS NULL
CREATE TABLE dbo.Enrollments (
    EnrollmentID   INT IDENTITY(1,1) PRIMARY KEY,
    StudentID      INT NOT NULL REFERENCES dbo.Students(StudentID) ON DELETE CASCADE,
    CourseID       INT NOT NULL REFERENCES dbo.Courses(CourseID) ON DELETE CASCADE,
    EnrollmentDate DATE DEFAULT GETDATE(),
    CONSTRAINT UQ_StudentCourse UNIQUE (StudentID, CourseID)
);
GO

-- ---------------------------------------------------------------------
-- Sample data (only added while the table is still empty)
-- ---------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM dbo.Students)
INSERT INTO dbo.Students (StudentNumber, FirstName, LastName, Department, Phone, Email)
VALUES ('2024001', 'Ali',    'Yilmaz', 'Computer Programming',  '555 111 22 33', 'ali.yilmaz@example.com'),
       ('2024002', 'Ayse',   'Demir',  'Computer Programming',  '555 222 33 44', 'ayse.demir@example.com'),
       ('2024003', 'Mehmet', 'Kaya',   'Information Technology', '555 333 44 55', 'mehmet.kaya@example.com'),
       ('2024004', 'Zeynep', 'Celik',  'Computer Programming',  '555 444 55 66', 'zeynep.celik@example.com'),
       ('2024005', 'Can',    'Arslan', 'Information Technology', '555 555 66 77', 'can.arslan@example.com');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Courses)
INSERT INTO dbo.Courses (CourseCode, CourseName, Credits, Semester)
VALUES ('CP101',  'Introduction to Programming', 4, 'Fall'),
       ('CP102',  'Database Management',        3, 'Fall'),
       ('CP103',  'Web Programming',            4, 'Spring'),
       ('CP104',  'Computer Networks',          3, 'Spring'),
       ('MAT101', 'Discrete Mathematics',       3, 'Fall');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Enrollments)
INSERT INTO dbo.Enrollments (StudentID, CourseID)
SELECT s.StudentID, c.CourseID
FROM (VALUES ('2024001', 'CP101'),
             ('2024001', 'CP102'),
             ('2024001', 'MAT101'),
             ('2024002', 'CP101'),
             ('2024002', 'CP103'),
             ('2024003', 'CP102'),
             ('2024003', 'CP104'),
             ('2024004', 'CP101'),
             ('2024004', 'CP102'),
             ('2024004', 'CP103'),
             ('2024004', 'CP104'),
             ('2024005', 'MAT101')
     ) AS v (StudentNumber, CourseCode)
JOIN dbo.Students s ON s.StudentNumber = v.StudentNumber
JOIN dbo.Courses  c ON c.CourseCode    = v.CourseCode;
GO

-- Quick check: shows how many rows each table has
SELECT (SELECT COUNT(*) FROM dbo.Students)    AS Students,
       (SELECT COUNT(*) FROM dbo.Courses)     AS Courses,
       (SELECT COUNT(*) FROM dbo.Enrollments) AS Enrollments;
GO

CREATE DATABASE SchoolDB
GO

USE SchoolDB
GO

CREATE TABLE Student
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100),
    Birth DATETIME,
    Gender BIT,
    ImgUrl NVARCHAR(500),
    Mssv NVARCHAR(50),
    Description NVARCHAR(500)
)
USE SchoolDB;

INSERT INTO Student (Name, Birth, Gender, ImgUrl, Mssv, Description) VALUES
('Nguyễn Văn A', '2003-01-15', 1, 'https://i.pravatar.cc/150?img=1', 'SV001', 'Sinh viên năm 2'),
('Trần Thị B', '2003-05-20', 0, 'https://i.pravatar.cc/150?img=2', 'SV002', 'Sinh viên năm 2'),
('Lê Văn C', '2002-08-10', 1, 'https://i.pravatar.cc/150?img=3', 'SV003', 'Sinh viên năm 3'),
('Phạm Thị D', '2003-11-25', 0, 'https://i.pravatar.cc/150?img=4', 'SV004', 'Sinh viên năm 2');

UPDATE Student SET Name = N'Nguyễn Văn An' WHERE Mssv = 'SV001';
UPDATE Student SET Name = N'Trần Thị Bình' WHERE Mssv = 'SV002';
UPDATE Student SET Name = N'Lê Văn Cường' WHERE Mssv = 'SV003';
UPDATE Student SET Name = N'Phạm Thị Dung' WHERE Mssv = 'SV004';
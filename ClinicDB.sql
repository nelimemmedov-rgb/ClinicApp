IF DB_ID('ClinicDB') IS NULL
    CREATE DATABASE ClinicDB;
GO

USE ClinicDB;
GO

IF OBJECT_ID('dbo.Specialties', 'U') IS NULL
    CREATE TABLE dbo.Specialties
    (
        SpecialtyId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(50) NOT NULL UNIQUE
    );
GO

IF OBJECT_ID('dbo.Doctors', 'U') IS NULL
    CREATE TABLE dbo.Doctors
    (
        DoctorId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Fee DECIMAL(10,2) NOT NULL CHECK (Fee > 0),
        Experience INT NOT NULL DEFAULT 0,
        SpecialtyId INT NOT NULL,
        FOREIGN KEY (SpecialtyId) REFERENCES dbo.Specialties(SpecialtyId)
    );
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Specialties WHERE Name = N'Kardiologiya')
    INSERT INTO dbo.Specialties (Name) VALUES (N'Kardiologiya');

IF NOT EXISTS (SELECT 1 FROM dbo.Specialties WHERE Name = N'Nevrologiya')
    INSERT INTO dbo.Specialties (Name) VALUES (N'Nevrologiya');

IF NOT EXISTS (SELECT 1 FROM dbo.Specialties WHERE Name = N'Pediatriya')
    INSERT INTO dbo.Specialties (Name) VALUES (N'Pediatriya');
GO

DELETE FROM dbo.Doctors
WHERE DoctorId > 5
  AND FullName IN
  (
      N'Aysel Məmmədova',
      N'Rauf Əliyev',
      N'Nigar Həsənova',
      N'Elvin Quliyev',
      N'Lalə Rzayeva'
  );
GO

INSERT INTO dbo.Doctors (FullName, Fee, Experience, SpecialtyId)
SELECT N'Aysel Məmmədova', 45.00, 8, SpecialtyId
FROM dbo.Specialties
WHERE Name = N'Kardiologiya'
  AND NOT EXISTS (SELECT 1 FROM dbo.Doctors WHERE FullName = N'Aysel Məmmədova');

INSERT INTO dbo.Doctors (FullName, Fee, Experience, SpecialtyId)
SELECT N'Rauf Əliyev', 40.00, 6, SpecialtyId
FROM dbo.Specialties
WHERE Name = N'Kardiologiya'
  AND NOT EXISTS (SELECT 1 FROM dbo.Doctors WHERE FullName = N'Rauf Əliyev');

INSERT INTO dbo.Doctors (FullName, Fee, Experience, SpecialtyId)
SELECT N'Nigar Həsənova', 35.00, 5, SpecialtyId
FROM dbo.Specialties
WHERE Name = N'Nevrologiya'
  AND NOT EXISTS (SELECT 1 FROM dbo.Doctors WHERE FullName = N'Nigar Həsənova');

INSERT INTO dbo.Doctors (FullName, Fee, Experience, SpecialtyId)
SELECT N'Elvin Quliyev', 30.00, 4, SpecialtyId
FROM dbo.Specialties
WHERE Name = N'Pediatriya'
  AND NOT EXISTS (SELECT 1 FROM dbo.Doctors WHERE FullName = N'Elvin Quliyev');

INSERT INTO dbo.Doctors (FullName, Fee, Experience, SpecialtyId)
SELECT N'Lalə Rzayeva', 32.50, 7, SpecialtyId
FROM dbo.Specialties
WHERE Name = N'Pediatriya'
  AND NOT EXISTS (SELECT 1 FROM dbo.Doctors WHERE FullName = N'Lalə Rzayeva');
GO

SELECT Doctors.DoctorId, Doctors.FullName, Doctors.Fee,
       Doctors.Experience, Specialties.Name AS SpecialtyName
FROM dbo.Doctors
INNER JOIN dbo.Specialties
    ON Doctors.SpecialtyId = Specialties.SpecialtyId
ORDER BY Doctors.DoctorId;
GO

SELECT Specialties.Name, COUNT(Doctors.DoctorId) AS DoctorCount
FROM dbo.Specialties
LEFT JOIN dbo.Doctors
    ON Specialties.SpecialtyId = Doctors.SpecialtyId
GROUP BY Specialties.Name;
GO

CREATE DATABASE ClinicDB;
GO

USE ClinicDB;
GO

CREATE TABLE Specialties
(
    SpecialtyId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE
);
GO

CREATE TABLE Doctors
(
    DoctorId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Fee DECIMAL(10,2) NOT NULL CHECK (Fee > 0),
    Experience INT NOT NULL DEFAULT 0,
    SpecialtyId INT NOT NULL,
    FOREIGN KEY (SpecialtyId) REFERENCES Specialties(SpecialtyId)
);
GO

INSERT INTO Specialties (Name)
VALUES
(N'Kardiologiya'),
(N'Nevrologiya'),
(N'Pediatriya');
GO

INSERT INTO Doctors (FullName, Fee, Experience, SpecialtyId)
VALUES
(N'Aysel Məmmədova', 45.00, 8, 1),
(N'Rauf Əliyev', 40.00, 6, 1),
(N'Nigar Həsənova', 35.00, 5, 2),
(N'Elvin Quliyev', 30.00, 4, 3),
(N'Lalə Rzayeva', 32.50, 7, 3);
GO

SELECT Doctors.FullName, Doctors.Fee, Doctors.Experience, Specialties.Name AS Specialty
FROM Doctors
INNER JOIN Specialties ON Doctors.SpecialtyId = Specialties.SpecialtyId;
GO

SELECT SpecialtyId, COUNT(*) AS DoctorCount
FROM Doctors
GROUP BY SpecialtyId;
GO

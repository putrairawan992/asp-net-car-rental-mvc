-- Create database (run on your SQL Server)
CREATE DATABASE CarRentalDb;
GO
USE CarRentalDb;
GO

-- If you prefer to manually create Cars and Rentals tables before running the app:
CREATE TABLE Cars (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MakeModel NVARCHAR(200) NOT NULL,
    PricePerDay DECIMAL(18,2) NOT NULL,
    LicensePlate NVARCHAR(50) NOT NULL,
    Status INT NOT NULL DEFAULT(0)
);
GO

CREATE TABLE Rentals (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CarId INT NOT NULL FOREIGN KEY REFERENCES Cars(Id),
    UserId NVARCHAR(128) NOT NULL, -- maps to ASP.NET Identity user id length
    RentDate DATETIME NOT NULL,
    ReturnDate DATETIME NOT NULL,
    TotalPrice DECIMAL(18,2) NOT NULL,
    ActualReturnDate DATETIME NULL
);
GO

-- Note: If you use Entity Framework Code First + Identity, EF will create the Identity tables automatically.
-- This SQL provides convenience if you prefer manual DB setup.

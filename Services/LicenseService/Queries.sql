CREATE DATABASE LicenseManagementDB;



--Tables---------
CREATE TABLE Agencies
(
    Id INT IDENTITY PRIMARY KEY,
    AgencyName NVARCHAR(200),
    TenantId UNIQUEIDENTIFIER
)

CREATE TABLE Users
(
    Id INT IDENTITY PRIMARY KEY,
    Username NVARCHAR(100),
    Role NVARCHAR(50),
    TenantId UNIQUEIDENTIFIER
)


CREATE TABLE Licenses
(
    Id INT IDENTITY PRIMARY KEY,
    ApplicantName NVARCHAR(200),
    LicenseType NVARCHAR(100),
    Status NVARCHAR(50),
    TenantId UNIQUEIDENTIFIER,
    CreatedDate DATETIME
)
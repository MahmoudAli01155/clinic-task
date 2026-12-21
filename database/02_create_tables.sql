USE ClinicDb;
GO

IF OBJECT_ID(N'dbo.Doctors', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Doctors
    (
        Id           UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Doctors PRIMARY KEY,
        NameAr       NVARCHAR(100)    NOT NULL,
        NameEn       NVARCHAR(100)    NOT NULL,
        Username     NVARCHAR(50)     NOT NULL,
        PasswordHash NVARCHAR(200)    NOT NULL,
        CreatedAt    DATETIME2(3)     NOT NULL CONSTRAINT DF_Doctors_CreatedAt DEFAULT SYSUTCDATETIME(),
        IsDeleted    BIT              NOT NULL CONSTRAINT DF_Doctors_IsDeleted DEFAULT 0,
        DeletedAt    DATETIME2(3)     NULL
    );

    CREATE UNIQUE INDEX UX_Doctors_Username
        ON dbo.Doctors (Username)
        WHERE IsDeleted = 0;
END
GO

IF OBJECT_ID(N'dbo.Patients', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Patients
    (
        Id          UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Patients PRIMARY KEY,
        DoctorId    UNIQUEIDENTIFIER NOT NULL CONSTRAINT FK_Patients_Doctors REFERENCES dbo.Doctors (Id),
        NameAr      NVARCHAR(100)    NOT NULL,
        NameEn      NVARCHAR(100)    NOT NULL,
        Gender      TINYINT          NOT NULL CONSTRAINT CK_Patients_Gender CHECK (Gender IN (1, 2)),
        DateOfBirth DATE             NOT NULL,
        PhoneNumber NVARCHAR(20)     NOT NULL,
        NationalId  NVARCHAR(14)     NOT NULL,
        Address     NVARCHAR(250)    NULL,
        CreatedAt   DATETIME2(3)     NOT NULL CONSTRAINT DF_Patients_CreatedAt DEFAULT SYSUTCDATETIME(),
        IsDeleted   BIT              NOT NULL CONSTRAINT DF_Patients_IsDeleted DEFAULT 0,
        DeletedAt   DATETIME2(3)     NULL
    );

    CREATE UNIQUE INDEX UX_Patients_NationalId
        ON dbo.Patients (NationalId)
        WHERE IsDeleted = 0;

    CREATE INDEX IX_Patients_DoctorId_CreatedAt
        ON dbo.Patients (DoctorId, CreatedAt DESC)
        WHERE IsDeleted = 0;
END
GO

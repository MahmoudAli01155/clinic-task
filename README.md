# Clinic Patient Registration

A small clinic application with two pages:

1. **Doctor login**
2. **Patient registration** (done through the logged-in doctor's account)

Stack: ASP.NET Core 8 (Clean Architecture, MediatR, FluentValidation, Dapper, SQL Server, JWT) and React 18 (Vite, TypeScript, React Hook Form, Zod).

## Features

- Patient names are stored in both Arabic (`NameAr`) and English (`NameEn`), validated on the client and the server.
- Soft delete on `Doctors` and `Patients` (`IsDeleted`, `DeletedAt`). Deleted rows are never returned and free up the national id for reuse (filtered unique index).
- Each doctor only sees and deletes their own patients.
- Passwords are stored as PBKDF2 hashes.

## Project structure

```
backend/src
  Clinic.Domain          entities, enums
  Clinic.Application     use cases (MediatR), validators, abstractions
  Clinic.Infrastructure  Dapper repositories, JWT, password hashing
  Clinic.Api             controllers, middleware, configuration
frontend/src
  app                    routing
  features/auth          login page, session context
  features/patients      registration page, form, table
  shared                 http client, storage, styles
database                 SQL scripts (same as below)
```

## 1. Database setup (SQL Server)

Run the scripts in this order. The same files exist in the `database` folder:

```
sqlcmd -S localhost -E -i database/01_create_database.sql
sqlcmd -S localhost -E -i database/02_create_tables.sql
sqlcmd -S localhost -E -i database/03_seed_doctor.sql
```

Or paste each block into SSMS / Azure Data Studio, in order. All scripts can be re-run safely.

### Step 1 - create the database

```sql
IF DB_ID(N'ClinicDb') IS NULL
    CREATE DATABASE ClinicDb;
GO
```

### Step 2 - create the tables

```sql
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
```

### Step 3 - seed the doctor account

```sql
USE ClinicDb;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Doctors WHERE Username = N'doctor')
BEGIN
    INSERT INTO dbo.Doctors (Id, NameAr, NameEn, Username, PasswordHash)
    VALUES
    (
        '7C9E6679-7425-40DE-944B-E07FC1F90AE7',
        N'د. محمد سمير',
        N'Dr. Mohamed Samir',
        N'doctor',
        N'100000.Wh8Mm+JEfTqBxvCdJ7ToZQ==.yc+eVFpFqekqtgua9leYbPFHXFyTnKlTvdbDWINSEy8='
    );
END
GO
```

Seeded login: username `doctor`, password `Doctor@123`.

The data lives in SQL Server, so it persists across application restarts.

## 2. Run the API

Set the connection string in `backend/src/Clinic.Api/appsettings.json` if needed (default: local SQL Server with Windows authentication). For SQL authentication use:

```
Server=localhost;Database=ClinicDb;User Id=sa;Password=<password>;TrustServerCertificate=True;
```

Change `Jwt:SecretKey` (at least 32 characters) before deploying; `dotnet user-secrets` is a good place for it.

```
cd backend/src/Clinic.Api
dotnet run
```

The API listens on `http://localhost:5080`.

## 3. Run the web app

```
cd frontend
npm install
npm run dev
```

Open `http://localhost:5173`. The dev server proxies `/api` to the API. To point at another API host, set `VITE_API_URL`.

## API

| Method | Route               | Auth | Description                        |
| ------ | ------------------- | ---- | ---------------------------------- |
| POST   | `/api/auth/login`   | no   | Doctor login, returns a JWT        |
| GET    | `/api/patients`     | yes  | Patients of the current doctor     |
| POST   | `/api/patients`     | yes  | Register a patient                 |
| DELETE | `/api/patients/{id}`| yes  | Soft delete a patient              |

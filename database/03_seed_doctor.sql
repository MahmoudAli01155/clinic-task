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

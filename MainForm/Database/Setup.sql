IF DB_ID(N'TouristDirectory') IS NULL
BEGIN
	CREATE DATABASE [TouristDirectory];
END
GO

USE [TouristDirectory];
GO

IF OBJECT_ID(N'dbo.Destinations', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Destinations
	(
		Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Destinations PRIMARY KEY,
		Name NVARCHAR(150) NOT NULL,
		Location NVARCHAR(150) NOT NULL,
		Category NVARCHAR(80) NOT NULL,
		Description NVARCHAR(1000) NULL,
		ImageFileName NVARCHAR(260) NULL,
		CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Destinations_CreatedAt DEFAULT SYSUTCDATETIME(),
		UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Destinations_UpdatedAt DEFAULT SYSUTCDATETIME()
	);

	CREATE INDEX IX_Destinations_Name ON dbo.Destinations(Name);
END
GO

IF COL_LENGTH(N'dbo.Destinations', N'ImageFileName') IS NULL
BEGIN
	ALTER TABLE dbo.Destinations ADD ImageFileName NVARCHAR(260) NULL;
END
GO

INSERT INTO dbo.Destinations (Name, Location, Category, Description, ImageFileName)
SELECT seed.Name, seed.Location, seed.Category, seed.Description, seed.ImageFileName
FROM (VALUES
	(N'Barasoain Church', N'Malolos, Bulacan', N'Church and heritage', N'Historic church known as a significant site in Philippine political history.', N'Barasoain Church (Malolos, Bulacan).jpg'),
	(N'Bonifacio Shrine', N'Manila', N'Monument and memorial', N'Monument honoring Andres Bonifacio, a key figure in the Philippine Revolution.', N'Bonifacio Shrine (Manila).jpg'),
	(N'Fort San Pedro', N'Cebu City', N'Historic fort', N'Triangular Spanish-era fort and historic landmark in Cebu City.', N'Fort San Pedro (Cebu City).jpg'),
	(N'Fort Santiago', N'Intramuros, Manila', N'Historic fort', N'Historic citadel within Intramuros, closely connected with Philippine colonial history.', N'Fort Santiago.jpg'),
	(N'Leyte Landing Memorial', N'Palo, Leyte', N'War memorial', N'Memorial commemorating the Allied landing at Leyte during World War II.', N'Leyte Landing Memorial (Palo, Leyte).jpg'),
	(N'Mt. Samat Shrine', N'Pilar, Bataan', N'War memorial', N'Memorial shrine honoring Filipino and American defenders of Bataan during World War II.', N'Mt. Samat Shrine (Bataan).jpg'),
	(N'Paoay Church', N'Paoay, Ilocos Norte', N'Church and heritage', N'Historic church recognized as one of the Baroque Churches of the Philippines.', N'Paoay Church (Ilocos Norte).jpg'),
	(N'Rizal Park', N'Manila', N'Park and landmark', N'Public park and national landmark honoring Philippine national hero Jose Rizal.', N'Rizal Park.png'),
	(N'San Agustin Church', N'Intramuros, Manila', N'Church and heritage', N'Historic church in Intramuros and part of the Baroque Churches of the Philippines UNESCO site.', N'San Agustin Church.jpg'),
	(N'Vigan Historic City', N'Vigan City, Ilocos Sur', N'Historic city', N'Historic city known for its preserved Spanish colonial-era streetscape.', N'Vigan Historic City.jpg')
) AS seed (Name, Location, Category, Description, ImageFileName)
WHERE NOT EXISTS
(
	SELECT 1
	FROM dbo.Destinations AS existing
	WHERE existing.Name = seed.Name
);

UPDATE existing
SET ImageFileName = seed.ImageFileName
FROM dbo.Destinations AS existing
INNER JOIN (VALUES
	(N'Barasoain Church', N'Barasoain Church (Malolos, Bulacan).jpg'),
	(N'Bonifacio Shrine', N'Bonifacio Shrine (Manila).jpg'),
	(N'Fort San Pedro', N'Fort San Pedro (Cebu City).jpg'),
	(N'Fort Santiago', N'Fort Santiago.jpg'),
	(N'Leyte Landing Memorial', N'Leyte Landing Memorial (Palo, Leyte).jpg'),
	(N'Mt. Samat Shrine', N'Mt. Samat Shrine (Bataan).jpg'),
	(N'Paoay Church', N'Paoay Church (Ilocos Norte).jpg'),
	(N'Rizal Park', N'Rizal Park.png'),
	(N'San Agustin Church', N'San Agustin Church.jpg'),
	(N'Vigan Historic City', N'Vigan Historic City.jpg')
) AS seed (Name, ImageFileName) ON seed.Name = existing.Name
WHERE NULLIF(existing.ImageFileName, N'') IS NULL;
GO

IF OBJECT_ID(N'dbo.VisitorRegistrations', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.VisitorRegistrations
	(
		Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_VisitorRegistrations PRIMARY KEY,
		DestinationId INT NOT NULL,
		VisitorName NVARCHAR(150) NOT NULL,
		ContactNumber NVARCHAR(50) NOT NULL,
		VisitDate DATE NOT NULL,
		Guests INT NOT NULL CONSTRAINT CK_VisitorRegistrations_Guests CHECK (Guests BETWEEN 1 AND 100),
		Status NVARCHAR(30) NOT NULL CONSTRAINT DF_VisitorRegistrations_Status DEFAULT N'Registered',
		RegisteredAt DATETIME2 NOT NULL CONSTRAINT DF_VisitorRegistrations_RegisteredAt DEFAULT SYSUTCDATETIME(),
		CONSTRAINT FK_VisitorRegistrations_Destinations FOREIGN KEY (DestinationId)
			REFERENCES dbo.Destinations(Id)
	);

	CREATE INDEX IX_VisitorRegistrations_VisitDate ON dbo.VisitorRegistrations(VisitDate);
END
GO

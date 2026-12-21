Create Table [dbo].[Athletes]
(
	[AthleteId] INT NOT NULL PRIMARY KEY,
	[ClubId] INT NOT NULL,
	[FirstName] NVARCHAR(50) NOT NULL,
	[LastName] NVARCHAR(50),
	[BirthDate] DATE,
	[Category] NVARCHAR(50),
	Foreign Key (ClubId) References [dbo].[SportsClubs](ClubId)
)
Create Table [dbo].[CompetitionResults]
(
	[ResultID] INT NOT NULL PRIMARY KEY,
	[AthleteId] INT NOT NULL,
	[CompetitionName] NVARCHAR(100) NOT NULL,
	[CompetitionDate] DATE NOT NULL,
	[ResultValue] Decimal(10, 2) NOT NULL,
	[Position] INT,
	[Points] INT,
	Foreign Key (AthleteId) References [dbo].[Athletes](AthleteId)
)
-- constraints
ALTER TABLE Athletes DROP CONSTRAINT IF EXISTS FK__Athletes__ClubId
ALTER TABLE CompetitionResults DROP CONSTRAINT IF EXISTS FK__CompetitionResults__AthleteId

-- С CASCADE DELETE
ALTER TABLE Athletes 
ADD CONSTRAINT FK__Athletes__ClubId 
FOREIGN KEY (ClubId) REFERENCES SportsClubs(ClubId) ON DELETE CASCADE

ALTER TABLE CompetitionResults 
ADD CONSTRAINT FK__CompetitionResults__AthleteId 
FOREIGN KEY (AthleteId) REFERENCES Athletes(AthleteId) ON DELETE CASCADE
CREATE TABLE [dbo].[tblProessional_Affiliation]
(
	[Id] INT NOT NULL PRIMARY KEY, 
    [userId] INT NOT NULL, 
    [nonProfitId] INT NOT NULL, 
    [Start_Date] DATE NULL, 
    [Position] TEXT NULL
)

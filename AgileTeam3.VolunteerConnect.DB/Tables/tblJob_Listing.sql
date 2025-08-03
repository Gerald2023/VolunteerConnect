CREATE TABLE [dbo].[tblJob_Listing]
(
	[Id] INT NOT NULL PRIMARY KEY, 
    [nonProfitId] INT NOT NULL, 
    [Title] NVARCHAR(50) NOT NULL, 
    [Date] DATE NOT NULL, 
    [Location] NVARCHAR(100) NOT NULL, 
    [Description] NVARCHAR(MAX) NOT NULL
)

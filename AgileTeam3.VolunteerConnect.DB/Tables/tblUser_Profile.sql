CREATE TABLE [dbo].[tblUser_Profile]
(
	[Id] INT NOT NULL PRIMARY KEY,
    [UserTypeId] INT NULL,
    [FirstName] NVARCHAR(50) NOT NULL, 
    [LastName] NVARCHAR(50) NOT NULL, 
    [Email] NVARCHAR(50) NOT NULL, 
    [Password] NVARCHAR(28) NOT NULL, 
    [ImagePath] NVARCHAR(50) NULL 
)

/*
Post-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.		
 Use SQLCMD syntax to include a file in the post-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the post-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/

:r .\DefaultData\Job_Listings.sql
:r .\DefaultData\Nonprofit_Businesses.sql
:r .\DefaultData\Professional_Affiliations.sql
:r .\DefaultData\User_Profiles.sql
:r .\DefaultData\\User_Types.sql
:r .\DefaultData\\JobUsers.sql
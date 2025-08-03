/*
 Pre-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be executed before the build script.	
 Use SQLCMD syntax to include a file in the pre-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the pre-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/

DROP TABLE IF EXISTS tblJob_Listing;
DROP TABLE IF EXISTS tblNonprofit_Business;
DROP TABLE IF EXISTS tblProessional_Affiliation;
DROP TABLE IF EXISTS tblUser_Profile;
DROP TABLE IF EXISTS tblUser_Type;
DROP TABLE IF EXISTS tblJob_User;




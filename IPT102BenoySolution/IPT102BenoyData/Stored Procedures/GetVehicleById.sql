CREATE PROCEDURE [dbo].[GetVehicleById]
	@VehicleID NVARCHAR(10) = NULL,
	@SubjectName VARCHAR(50) = NULL,
	@Units INT = NULL,
	@SubjectCode NVARCHAR(50) = NULL
AS
	BEGIN
	UPDATE [dbo].[Subjects]
	SET 
		[SubjectName] = @SubjectName,
		[Units] = @Units,
		[SubjectCode] = @SubjectCode
	WHERE 
		[SubjectID] = @SubjectID
	END
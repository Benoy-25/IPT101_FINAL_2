CREATE PROCEDURE [dbo].[DeleteVehicle]
	@VehicleId INT = Null
AS
	BEGIN
	DELETE FROM [dbo].[Vehicle]
	WHERE VehicleId = @VehicleId	
	END
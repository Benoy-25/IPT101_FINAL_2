CREATE PROCEDURE [dbo].[GetVehicleById]
    @VehicleID INT
AS
BEGIN
    SELECT VehicleId, PlateNumber, Model, Color, VehicleType
    FROM [dbo].[Vehicle]
    WHERE VehicleId = @VehicleID
END

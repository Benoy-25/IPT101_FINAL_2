CREATE PROCEDURE [dbo].[UpdateVehicle]
	@VehicleId INT = NULL,
	 @PlateNumber NVARCHAR(50),
	 @Model NVARCHAR(50) = NULL,
	 @Color NVARCHAR(50) = NULL,
	 @VehicleType NVARCHAR(50) = NULL
AS
BEGIN
	UPDATE [dbo].[Vehicle]
	SET [PlateNumber] = @PlateNumber,
		[Model] = @Model,
		[Color] = @Color,
		[VehicleType] = @VehicleType
	WHERE [VehicleId]= @VehicleId
END


CREATE PROCEDURE [dbo].[CreateVehicle]
	@VehicleId INT,
	 @PlateNumber NVARCHAR(50) NOT NULL,
	 @Model NVARCHAR(50) NULL,
	@Color NVARCHAR(50) NULL,
	 @VehicleType NVARCHAR(50) NULL
AS
	BEGIN
	INSERT INTO [dbo].[Vehicle] (VehicleId,PlateNumber, Model, Color, VehicleType)
	VALUES (@VehicleId, @PlateNumber, @Model, @Color, @VehicleType)	
	END
	
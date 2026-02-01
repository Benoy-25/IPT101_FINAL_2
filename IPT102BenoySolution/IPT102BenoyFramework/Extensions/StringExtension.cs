using Dapper;
using IPT102BenoyDomain.Models;
using System;
using System.Collections.Generic;
using System.Data;	
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace IPT102BenoyFramework.Extensions;

public static class RoomExtension
{

	public static DynamicParameters ToVehicleDynamicParameters(this VehicleModel model)
	{
		var parameters = new DynamicParameters();
		parameters.Add("@VehicleId", model.VehicleId, DbType.Int32);
		parameters.Add("@PlateNumber", model.PlateNumber, DbType.String);
		parameters.Add("@Model", model.Model, DbType.String);
		parameters.Add("@Color", model.Color, DbType.String);
		parameters.Add("@VehicleType", model.VehicleType, DbType.String);
		return parameters;
	}
}


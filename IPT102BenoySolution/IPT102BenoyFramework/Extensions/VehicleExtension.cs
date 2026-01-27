using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using IPT102BenoyDomain.Models;	

namespace IPT102BenoyFramework.Extensions;

public static class VehicleExtension
{
	public static DynamicParameters ToVehicleDynamicParameters(this VehicleModel model)
	{
		var parameters = new DynamicParameters();
		parameters.Add("@VehicleId", model.VehicleId, DbType.Int32, ParameterDirection.Input);
		parameters.Add("@PlateNumber", model.PlateNumber, DbType.String, ParameterDirection.Input);
		parameters.Add("@Model", model.Model, DbType.String, ParameterDirection.Input);
		parameters.Add("@Color", model.Color, DbType.String, ParameterDirection.Input);
		parameters.Add("@VehicleType", model.VehicleType, DbType.Int32, ParameterDirection.Input);
		return parameters;
	}
}
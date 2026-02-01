using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;	
using Dapper;

namespace IPT102BenoyFramework.Extensions;

public static class VehicleExtension
{

	public static DynamicParameters ToDynamicParameters(this string plateNumber, string number)
	{
		var parameters = new DynamicParameters();
		parameters.Add($"@{number}", plateNumber, DbType.String, ParameterDirection.Input);
		return parameters;
	}
}

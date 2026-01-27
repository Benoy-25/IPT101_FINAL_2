using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using System.Data;

namespace IPT102BenoyFramework.Extensions;

public static class StringExtension
{
	public static DynamicParameters ToDynamicParameters(this string value, string name)
	{
		var parameters = new DynamicParameters();
		parameters.Add($"@{name}", value, DbType.String, ParameterDirection.Input);
		return parameters;
	}
}

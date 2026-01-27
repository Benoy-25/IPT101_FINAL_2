using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Dapper;
using IPT102BenoyDomain.Models;
using IPT102BenoyDomain.Queries;
using IPT102BenoyFramework.Extensions;
using IPT102BenoyRepository.Interface;

namespace IPT102BenoyFramework.Queries;

public class GetVehicleByPlateNumber : IGetVehicleByPlateNumber
{
	private readonly string _connectionName = "DefaultConnection";
	private readonly string _storedProcedureName;
	private readonly IRepository _repository;

	public GetVehicleByPlateNumber(IRepository repository)
	{
		_storedProcedureName = "[dbo].[GetSubjectByCode]";
		_repository = repository;
	}

	public async Task<VehicleModel?> ExecuteAsync(string code)
	{
		var parameters = code.ToDynamicParameters("Code");
		var data = await _repository.GetDataAsync<VehicleModel>(_connectionName, _storedProcedureName, parameters);

		return data.FirstOrDefault();
	}
}

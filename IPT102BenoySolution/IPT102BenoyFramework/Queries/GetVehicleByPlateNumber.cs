using IPT102BenoyFramework.Extensions;
using IPT102BenoyDomain.Models;
using IPT102BenoyDomain.Queries;
using IPT102BenoyRepository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IPT102BenoyFramework.Queries;

public class GetVehicleByPlateNumber : IGetVehicleByPlateNumber
{

	private readonly string _connectionName = "Default Connection";
	private readonly string _storedProcedure;
	private readonly IRepository _repository;

	public GetVehicleByPlateNumber(IRepository repository)
	{
		_storedProcedure = "[dbo].[GetVehicleByPlateNumber]";
		_repository = repository;
	}

	public async Task<VehicleModel?> ExecuteAsync(string plateNumber)
	{
		var parameters = plateNumber.ToDynamicParameters("plateNumber");
		var result = await _repository.GetDataAsync<VehicleModel>(_connectionName, _storedProcedure, parameters);
		return result.FirstOrDefault();
	}
}

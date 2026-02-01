using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IPT102BenoyDomain.Commands;
using IPT102BenoyDomain.Models;
using IPT102BenoyFramework.Extensions;
using IPT102BenoyRepository.Interface;

namespace IPT102BenoyFramework.Commands;

public class CreateVehicle : ICreateVehicle
{
	private readonly string _connectionName = "Default Connection";
	private readonly string _storedProcedure;
	private readonly IRepository _repository;
	public CreateVehicle(IRepository repository)
	{
		_storedProcedure = "[dbo].[CreateVehicle]";
		_repository = repository;
	}

	public async Task<bool> ExecuteAsync(VehicleModel model)
	{

		var parameters = model.ToVehicleDynamicParameters();
		return await _repository.SaveDataAsync(_connectionName, _storedProcedure, parameters);
	}
}



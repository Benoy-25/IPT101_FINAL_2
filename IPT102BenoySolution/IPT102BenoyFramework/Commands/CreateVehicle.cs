using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IPT102BenoyDomain.Models;
using IPT102BenoyDomain.Commands;
using IPT102BenoyFramework.Extensions;
using IPT102BenoyRepository.Interface;


namespace IPT102BenoyFramework.Commands;

public class CreateVehicle : ICreateVehicle
{
	private readonly string _connectionName = "DefaultConnection";
	private readonly string _storedProcedureName;
	private readonly IRepository _reposository;

	public CreateVehicle(IRepository reposository)
	{
		_storedProcedureName = "[dbo].[CreateVehicle]";
		_reposository = reposository;
	}

	public async Task<bool> ExecuteAsync(VehicleModel model)
	{
		var parameters = model.ToVehicleDynamicParameters();
		return await _reposository.SaveDataAsync(_connectionName, _storedProcedureName, parameters);
	}
}

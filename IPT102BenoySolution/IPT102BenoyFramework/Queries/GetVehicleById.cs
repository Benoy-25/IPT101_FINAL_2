using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IPT102BenoyDomain.Models;
using IPT102BenoyFramework.Extensions;
using IPT102BenoyRepository.Interface;

namespace IPT102BenoyFramework.Queries;

public class GetVehicleById
{
	private readonly string _connectionName = "DefaultConnection";
	private readonly string _storedProcedureName;
	private readonly IRepository _repository;
	public GetVehicleById(IRepository repository)
	{
		_connectionName = "DefaultConnection";
		_storedProcedureName = "[dbo].[GetSubjectByID]";
		_repository = repository;
	}
	public async Task<VehicleModel?> ExecuteAsync(string id)
	{
		var parameters = id.ToDynamicParameters("ID");
		var data = await _repository.GetDataAsync<VehicleModel>(_connectionName, _storedProcedureName, parameters);

		return data.FirstOrDefault();
	}
}

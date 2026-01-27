using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using IPT102BenoyRepository.Interface;
using Dapper;
using System.Data;

namespace IPT102BenoyRepository;

public class Repository : IRepository
{
	private readonly IConfiguration _configuration;
	private readonly IRepository _repository;

	public Repository(IConfiguration configuration)
	{
		_configuration = configuration;
	}

	public async Task<IEnumerable<T>> GetDataAsync<T>(string connectionName,
	   string storedProcName,
	   DynamicParameters parameters = null)
	{
		IEnumerable<T> result;

		var connectionString = _configuration.GetConnectionString(connectionName);
		using var connection = new SqlConnection(connectionString);
		if (parameters is not null) result = await connection.QueryAsync<T>(storedProcName,
			param: parameters,
			commandType: CommandType.StoredProcedure);
		else result = await connection.QueryAsync<T>(storedProcName,
			commandType: CommandType.StoredProcedure);

		return result;
	}

	public async Task<bool> SaveDataAsync(string connectionName,
		string storedProcName,
		DynamicParameters parameters = null)
	{
		int rowsAffected = 0;
		var connectionString = _configuration.GetConnectionString(connectionName);

		using var connection = new SqlConnection(connectionString);

		if (parameters is not null) rowsAffected = await connection.ExecuteAsync(storedProcName,
			param: parameters,
			commandType: CommandType.StoredProcedure);
		else rowsAffected = await connection.ExecuteAsync(storedProcName,
			commandType: CommandType.StoredProcedure);

		return rowsAffected > 0;
	}


}
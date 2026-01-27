using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace IPT102BenoyRepository.Interface;

public interface IRepository
{
	public Task<IEnumerable<Room>> GetDataAsync<Room>(
		string connectionString,
		string storedProcedure,
		DynamicParameters parameters = null);

	public Task<bool> SaveDataAsync(
		string connectionString,
		string storedProcedure,
		DynamicParameters parameters = null);
}

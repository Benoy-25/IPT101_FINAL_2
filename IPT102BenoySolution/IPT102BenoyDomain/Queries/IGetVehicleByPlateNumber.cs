using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IPT102BenoyDomain.Models;

namespace IPT102BenoyDomain.Queries;

public interface IGetVehicleByPlateNumber
{
	Task<VehicleModel?> ExecuteAsync(string number);
}

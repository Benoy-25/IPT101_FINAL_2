using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace IPT102BenoyDomain.Models;

public class VehicleModel
{
	public int? VehicleId { get; set; }
	public string? PlateNumber { get; set; }	
	public string? Model { get; set; }
	public string? Color { get; set; }
	public string? VehicleType { get; set; }
}
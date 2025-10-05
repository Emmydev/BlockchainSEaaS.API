using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Application.DTOs.Request
{
	public class CreateSensor
	{
		public string Name { get; set; }
		public string Type { get; set; }
		public string Location { get; set; }
	}
}

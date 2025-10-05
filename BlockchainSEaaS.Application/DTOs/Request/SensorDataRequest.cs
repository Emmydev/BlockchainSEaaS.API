using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Application.DTOs.Request
{
	public class SensorDataRequest
	{
		public int SensorId { get; set; }
		public float Value { get; set; }
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Application.DTOs.Request
{
	public class OnchainDataRequest
	{
		public int SensorDataId { get; set; }
		public float Value { get; set; }
	}
}

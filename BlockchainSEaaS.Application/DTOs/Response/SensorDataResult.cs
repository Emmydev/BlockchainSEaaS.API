using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Application.DTOs.Response
{
	public class SensorDataResult
	{
		public string sensorId { get; set; }
		public string hash { get; set; }
		public string txHash { get; set; }
		public long blockNumber { get; set; }
	}
}

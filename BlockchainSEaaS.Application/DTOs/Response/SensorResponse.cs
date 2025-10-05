using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Application.DTOs.Response
{
	public class SensorResponse
	{
		public int SensorId { get; set; }
		public string Name { get; set; }
		public string Type { get; set; }
		public string Location { get; set; }
		public string ClientSecret { get; set; }
		public DateTime CreatedAt { get; set; }
	}
}

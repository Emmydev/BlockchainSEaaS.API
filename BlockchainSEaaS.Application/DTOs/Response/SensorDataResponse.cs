using BlockchainSEaaS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Application.DTOs.Response
{
	public class SensorDataResponse
	{
		public int SensorDataId { get; set; }
		public int SensorId { get; set; }
		public string SensorName { get; set; }
		public string SensorLocation { get; set; }
		public string SensorType { get; set; }
		public float Value { get; set; }
		public DateTime Timestamp { get; set; }
		public string DataHash { get; set; }
		public string? TxHash { get; set; }
		public long? BlockNumber { get; set; }
		public bool IsAuthentic { get; set; }
	}
}

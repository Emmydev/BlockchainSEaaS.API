using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Domain.Entities
{
	public class SensorData: CommonEntity
	{
		[Key]
		public int SensorDataId { get; set; }
		public int SensorId { get; set; }
		public float Value { get; set; }
		public string? DataHash { get; set; }
		public string? TxHash { get; set; }
		public long? BlockNumber { get; set; }
		public Sensor Sensor { get; set; }
	}
}

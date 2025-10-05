using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Domain.Entities
{
	public class Sensor: CommonEntity
	{
		[Key]
		public int SensorId { get; set; }
		public string Name { get; set; }
		public string Type { get; set; }
		public string Location { get; set; }
		public string ClientSecret { get; set; }
	}
}

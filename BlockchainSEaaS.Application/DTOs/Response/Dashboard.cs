using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Application.DTOs.Response
{
	public class Dashboard
	{
		public int TotalSensors { get; set; }
		public int ActiveSensors { get; set; }
		public int InActiveSensors { get; set; }
	}
}

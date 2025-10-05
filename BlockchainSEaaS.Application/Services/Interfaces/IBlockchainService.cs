using BlockchainSEaaS.Application.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Application.Services.Interfaces
{
	public interface IBlockchainService
	{
		Task<SensorDataResult> SaveSensorData(string sensorDataId, string hash);
		Task<OnChainData> GetSensorDataById(int sensorDataId);
	}
}

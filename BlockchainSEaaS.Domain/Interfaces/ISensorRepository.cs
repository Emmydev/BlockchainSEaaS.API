using BlockchainSEaaS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Domain.Interfaces
{
	public interface ISensorRepository
	{
		Task<SensorData> LogSensorData(int sensorId, float value);
		Task<bool> UpdateTxHash(int sensorDataId, string hash, string txHash, long blockNumber);
		Task<List<SensorData>> GetAllSensorData();
		Task<SensorData> GetSensorDataById(int sensorDataId);
		Task<Sensor> CreateSensor(string name, string type, string location);
		Task<List<Sensor>> GetAllSensor();
		Task<Sensor> GetSensorById(int sensorId);
		Task<bool> UpdateSensor(int sensorId, string name, string type, string location);
	}
}

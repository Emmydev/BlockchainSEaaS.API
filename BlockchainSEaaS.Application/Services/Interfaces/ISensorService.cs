using BlockchainSEaaS.Application.DTOs.Request;
using BlockchainSEaaS.Application.DTOs.Response;
using BlockchainSEaaS.Domain.Entities;
using Lending.BLL.Contracts.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Application.Services.Interfaces
{
	public interface ISensorService
	{
		Task<APIResponse> LogSensorData(SensorDataRequest data);
		Task<APIResponse<List<SensorDataResponse>>> GetAllSensorData();
		Task<APIResponse<SensorDataResponse>> GetSensorData(string sensorDataId);
		Task<APIResponse> CreateSensor(CreateSensor sensor);
		Task<APIResponse<List<SensorResponse>>> GetAllSensor();
		Task<APIResponse<SensorResponse>> GetSensor(string sensorId);
		Task<APIResponse<Dashboard>> GetDashboard();
		Task<APIResponse<List<SensorDataResponse>>> GetReadings(string date, string type, string location);
	}
}

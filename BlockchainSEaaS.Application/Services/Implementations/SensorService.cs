using BlockchainSEaaS.Application.DTOs.Request;
using BlockchainSEaaS.Application.DTOs.Response;
using BlockchainSEaaS.Application.Services.Interfaces;
using BlockchainSEaaS.Domain.Entities;
using BlockchainSEaaS.Domain.Interfaces;
using Lending.BLL.Contracts;
using Lending.BLL.Contracts.Response;
using Nethereum.RPC.Eth.DTOs;
using Nethereum.Web3;
using Nethereum.Web3.Accounts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BlockchainSEaaS.Application.Services.Implementations
{
	public class SensorService : ISensorService
	{
		private readonly ISensorRepository _sensorRepository;
		private readonly IBlockchainService _blockchainService;

		public SensorService(ISensorRepository sensorRepository, IBlockchainService blockchainService)
		{
			_sensorRepository = sensorRepository;
			_blockchainService = blockchainService;
		}
		public async Task<APIResponse> LogSensorData(SensorDataRequest data)
		{
			if (data == null)
				return new APIResponse { StatusCode = HttpStatusCode.BadRequest, Status = Codes.InvalidInput, Message = Messages.InValidInput };

			var result = await _sensorRepository.LogSensorData(data.SensorId, data.Value);

			var onchainDataRequest = new OnchainDataRequest
			{
				SensorDataId = result.SensorDataId,
				Value = result.Value
			};

			var json = JsonSerializer.Serialize(onchainDataRequest);
			var hash = ComputeSha256Hash(json);

			var blockchainResult = await _blockchainService.SaveSensorData(result.SensorDataId.ToString(), hash);

			if (blockchainResult == null) {
				return new APIResponse { StatusCode = HttpStatusCode.InternalServerError, Status = Codes.OtherErrors, Message = "Sensor data could not be saved on blockchain" };
			}

			await _sensorRepository.UpdateTxHash(result.SensorDataId, hash, blockchainResult.txHash, blockchainResult.blockNumber);

			return new APIResponse { StatusCode = HttpStatusCode.OK, Status = Codes.Successful, Message = Messages.Success };
		}
		public async Task<APIResponse<List<SensorDataResponse>>> GetAllSensorData()
		{
			var sensorData = await _sensorRepository.GetAllSensorData();

			var sensorDataResponse = sensorData.Select(x => new SensorDataResponse
			{
				SensorDataId = x.SensorDataId,
				SensorId = x.SensorId,
				SensorName = x.Sensor.Name,
				SensorLocation = x.Sensor.Location,
				SensorType = x.Sensor.Type,
				Value = x.Value,
				Timestamp = x.CreatedAt,
				DataHash = x.DataHash,
				TxHash = x.TxHash,
				BlockNumber = x.BlockNumber,
				IsAuthentic = VerifyAuthenticity(x, x.SensorDataId)
			}).OrderByDescending(x=>x.Timestamp).ToList();

			return new APIResponse<List<SensorDataResponse>> { StatusCode = HttpStatusCode.OK, Status = Codes.Successful, Message = Messages.GetSuccess, Result = sensorDataResponse };
		}
		public async Task<APIResponse<SensorDataResponse>> GetSensorData(string sensorDataId)
		{
			var sensorData = await _sensorRepository.GetSensorDataById(int.Parse(sensorDataId));
			if (sensorData == null)
				return new APIResponse<SensorDataResponse> { StatusCode = HttpStatusCode.NotFound, Status = Codes.InvalidInput, Message = Messages.InValidInput };

			var sensorDataResponse = new SensorDataResponse
			{
				SensorDataId = sensorData.SensorDataId,
				SensorId = sensorData.SensorId,
				SensorName = sensorData.Sensor.Name,
				SensorLocation = sensorData.Sensor.Location,
				SensorType = sensorData.Sensor.Type,
				Value = sensorData.Value,
				Timestamp = sensorData.CreatedAt,
				DataHash = sensorData.DataHash,
				TxHash = sensorData.TxHash,
				BlockNumber = sensorData.BlockNumber,
			};

			return new APIResponse<SensorDataResponse> { StatusCode = HttpStatusCode.OK, Status = Codes.Successful, Message = Messages.GetSuccess, Result = sensorDataResponse };
		}
		public async Task<APIResponse> CreateSensor(CreateSensor sensor)
		{
			var result = await _sensorRepository.CreateSensor(sensor.Name, sensor.Type, sensor.Location);
			return new APIResponse { StatusCode = HttpStatusCode.Created, Status = Codes.Successful, Message = Messages.Success };
		}
		public async Task<APIResponse<List<SensorResponse>>> GetAllSensor()
		{
			var sensors = await _sensorRepository.GetAllSensor();

			var sensorResponse = sensors.Select(x => new SensorResponse
			{
				SensorId = x.SensorId,
				Name = x.Name,
				Location = x.Location,
				Type = x.Type,
				CreatedAt = x.CreatedAt,
				ClientSecret = x.ClientSecret,
			}).ToList();

			return new APIResponse<List<SensorResponse>> { StatusCode = HttpStatusCode.OK, Status = Codes.Successful, Message = Messages.GetSuccess, Result = sensorResponse };
		}

		public async Task<APIResponse<SensorResponse>> GetSensor(string sensorId)
		{
			var sensor = await _sensorRepository.GetSensorById(int.Parse(sensorId));

			if (sensor == null)
				return new APIResponse<SensorResponse> { StatusCode = HttpStatusCode.NotFound, Status = Codes.InvalidInput, Message = Messages.InValidInput };

			var sensorResponse = new SensorResponse
			{
				SensorId = sensor.SensorId,
				Name = sensor.Name,
				Location = sensor.Location,
				Type = sensor.Type,
				CreatedAt = sensor.CreatedAt,
				ClientSecret = sensor.ClientSecret,
			};

			return new APIResponse<SensorResponse> { StatusCode = HttpStatusCode.OK, Status = Codes.Successful, Message = Messages.GetSuccess, Result = sensorResponse };
		}
		public async Task<APIResponse<Dashboard>> GetDashboard()
		{
			var sensors = await _sensorRepository.GetAllSensor();
			int allSensors = sensors.Where(x => x.Deleted == false).Count();
			int activeSensors = sensors.Where(x => x.Deleted == false).Count();
			int inActiveSensors = sensors.Where(x => x.Deleted == true).Count();

			var dashboardCount = new Dashboard
			{
				TotalSensors = allSensors,
				ActiveSensors = activeSensors,
				InActiveSensors = inActiveSensors
			};
			return new APIResponse<Dashboard> { StatusCode = HttpStatusCode.OK, Status = Codes.Successful, Message = Messages.GetSuccess, Result = dashboardCount };
		}
		private string ComputeSha256Hash(string rawData)
		{
			using var sha256 = SHA256.Create();
			var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
			return "0x" + BitConverter.ToString(bytes).Replace("-", "").ToLower();
		}

		public async Task<APIResponse<List<SensorDataResponse>>> GetReadings(string date, string type, string location)
		{
			var sensorData = await _sensorRepository.GetAllSensorData();

			if (!string.IsNullOrWhiteSpace(date))
				sensorData = sensorData?.Where(x => x.CreatedAt.ToString("dd-MMM-yyyy") == (Convert.ToDateTime(date).ToString("dd-MMM-yyyy"))).ToList();
			if (!string.IsNullOrWhiteSpace(location))
				sensorData = sensorData?.Where(x => x.Sensor.Location.ToLower().Contains(location.ToLower())).ToList();
			if (!string.IsNullOrWhiteSpace(type))
				sensorData = sensorData?.Where(x => x.Sensor.Type.ToLower().Contains(type.ToLower())).ToList();

			var sensorDataResponse = sensorData?.Select(x => new SensorDataResponse
			{
				SensorDataId = x.SensorDataId,
				SensorId = x.SensorId,
				SensorName = x.Sensor.Name,
				SensorLocation = x.Sensor.Location,
				SensorType = x.Sensor.Type,
				Value = x.Value,
				Timestamp = x.CreatedAt,
				DataHash = x.DataHash,
				TxHash = x.TxHash,
				BlockNumber = x.BlockNumber,
				IsAuthentic = VerifyAuthenticity(x, x.SensorDataId)
			}).OrderByDescending(x=>x.Timestamp).ToList();

			return new APIResponse<List<SensorDataResponse>> { StatusCode = HttpStatusCode.OK, Status = Codes.Successful, Message = Messages.GetSuccess, Result = sensorDataResponse };
		}
		private bool VerifyAuthenticity(SensorData sensorData, int sensorDataId)
		{
			var offChainData = new OnchainDataRequest
			{
				SensorDataId = sensorDataId,
				Value = sensorData.Value,
			};

			var json = JsonSerializer.Serialize(offChainData);
			var hash = ComputeSha256Hash(json);

			var onchainHash = _blockchainService.GetSensorDataById(sensorDataId);

			if(onchainHash ==  null)
				return false;
			if(hash != onchainHash.Result.Hash)
				return false;

			return true;

		}
	}
}

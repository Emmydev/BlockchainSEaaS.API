using BlockchainSEaaS.Application.DTOs.Request;
using BlockchainSEaaS.Domain.Entities;
using BlockchainSEaaS.Domain.Interfaces;
using BlockchainSEaaS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Infrastructure.Repositories
{
	public class SensorRepository: ISensorRepository
	{
		private readonly ApplicationDbContext _context;

		public SensorRepository(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<SensorData> LogSensorData(int sensorId, float value)
		{
			var sensorData = new SensorData
			{
				SensorId = sensorId,
				Value = value
			};

			_context.SensorData.Add(sensorData);
			await _context.SaveChangesAsync();
			
			return sensorData;

		}

		public async Task<bool> UpdateTxHash(int sensorDataId, string hash, string txHash, long blockNumber)
		{
			var sensorData = await _context.SensorData.Where(x=>x.SensorDataId == sensorDataId).FirstOrDefaultAsync();
			if (sensorData == null)
				return false;

			sensorData.DataHash = hash;
			sensorData.TxHash = txHash;
			sensorData.BlockNumber = blockNumber;
			_context.SaveChanges();

			return true;
		}

		public async Task<List<SensorData>> GetAllSensorData()
		{
			var sensors = await _context.SensorData.Include(x=>x.Sensor).ToListAsync();
			return sensors;
		}

		public async Task<SensorData> GetSensorDataById(int sensorDataId)
		{
			var sensorData = await _context.SensorData.Where(x=>x.SensorDataId == sensorDataId).Include(x => x.Sensor).FirstOrDefaultAsync();
			return sensorData;
		}

		public async Task<Sensor> CreateSensor(string name, string type, string location)
		{
			var clientSecret = GenerateSecretKey(30);
			var sensor = new Sensor
			{
				Name = name,
				Type = type,
				Location = location,
				ClientSecret = clientSecret
			};

			_context.Sensor.Add(sensor);
			await _context.SaveChangesAsync();

			return sensor;
		}

		public async Task<List<Sensor>> GetAllSensor()
		{
			var sensors = await _context.Sensor.ToListAsync();
			return sensors;
		}

		public async Task<Sensor> GetSensorById(int sensorId)
		{
			var sensors = await _context.Sensor.Where(x=>x.SensorId == sensorId).FirstOrDefaultAsync();
			return sensors;
		}
		public async Task<bool> UpdateSensor(int sensorId, string name, string type, string location)
		{
			var sensor = await _context.Sensor.Where(x => x.SensorId == sensorId).FirstOrDefaultAsync();

			sensor.Name = name;
			sensor.Type = type;
			sensor.Location = location;

			await _context.SaveChangesAsync();
			return true;
		}
		private static string GenerateSecretKey(int length)
		{
			const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
			var bytes = RandomNumberGenerator.GetBytes(length);
			var result = new char[length];
			for (int i = 0; i < length; i++)
				result[i] = chars[bytes[i] % chars.Length];

			return new string(result);
		}
	}
}

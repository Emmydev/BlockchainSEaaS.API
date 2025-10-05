using BlockchainSEaaS.Application.DTOs.Response;
using BlockchainSEaaS.Application.Services.Interfaces;
using BlockchainSEaaS.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Cmp;
using Org.BouncyCastle.Asn1.Crmf;
using Org.BouncyCastle.Asn1.Ocsp;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Application.Services.Implementations
{
	public class BlockchainService : IBlockchainService
	{
		private readonly IConfiguration _configuration;

		public BlockchainService(IConfiguration configuration)
		{
			_configuration = configuration;
		}

		public async Task<SensorDataResult> SaveSensorData(string sensorDataId, string hash)
		{
			var client = new RestClient(_configuration["BlockchainService:BaseURL"].ToString());
			var request = new RestRequest($"save-sensor", Method.Post);
			
			request.AddJsonBody(new
			{
				sensorId = sensorDataId,
				hash
			});

			RestResponse response = await client.ExecuteAsync(request);

			if (response.StatusCode != HttpStatusCode.OK && response.StatusCode != HttpStatusCode.BadRequest)
				return null;

			var result = JsonConvert.DeserializeObject<SensorDataResult>(response.Content);
			return result;
			
		}
		public async Task<OnChainData> GetSensorDataById(int sensorDataId)
		{
			var client = new RestClient(_configuration["BlockchainService:BaseURL"].ToString());
			var request = new RestRequest($"sensor/{sensorDataId}", Method.Get);

			RestResponse response = await client.ExecuteAsync(request);

			if (response.StatusCode != HttpStatusCode.OK && response.StatusCode != HttpStatusCode.BadRequest)
				return null;

			var result = JsonConvert.DeserializeObject<OnChainData>(response.Content);
			return result;
		}
	}
}

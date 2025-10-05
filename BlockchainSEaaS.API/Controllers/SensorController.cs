using BlockchainSEaaS.API.Extensions;
using BlockchainSEaaS.Application.DTOs.Request;
using BlockchainSEaaS.Application.Services.Interfaces;
using Lending.BLL.Contracts;
using Lending.BLL.Contracts.Response;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BlockchainSEaaS.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
	[RequireCustomHeaders]
	public class SensorController : Controller
    {
		private readonly ISensorService _sensorService;

		public SensorController(ISensorService sensorService)
		{
			_sensorService = sensorService;
		}
		[HttpPost("SendSensorData")]
		public async Task<IActionResult> SendSensorData([FromBody] SensorDataRequest dataRequest)
		{
			if (!ModelState.IsValid)
				return BadRequest(APIResponse.InvalidValidationResponse(ModelState));

			var authorizationHeader = Request.Headers["APIKey"];
			if (string.IsNullOrEmpty(authorizationHeader))
			{
				var authResponse = new APIResponse<string> { StatusCode = HttpStatusCode.Unauthorized, Status = Codes.OtherErrors, Message = $"API Key is missing in header" };
				return StatusCode((int)authResponse.StatusCode, authResponse);
			}

			var response = await _sensorService.LogSensorData(dataRequest);
			return StatusCode((int)response.StatusCode, response);
		}
		[HttpGet("GetAllSensorData")]
		public async Task<IActionResult> GetAllSensorData()
		{
			if (!ModelState.IsValid)
				return BadRequest(APIResponse.InvalidValidationResponse(ModelState));

			var response = await _sensorService.GetAllSensorData();
			return StatusCode((int)response.StatusCode, response);
		}
		[HttpGet("GetSensorDataById")]
		public async Task<IActionResult> GetSensorDataById(string sensorDataId)
		{
			if (!ModelState.IsValid)
				return BadRequest(APIResponse.InvalidValidationResponse(ModelState));

			var response = await _sensorService.GetSensorData(sensorDataId);
			return StatusCode((int)response.StatusCode, response);
		}
		[HttpPost("CreateSensor")]
		public async Task<IActionResult> CreateSensor([FromBody] CreateSensor sensor)
		{
			if (!ModelState.IsValid)
				return BadRequest(APIResponse.InvalidValidationResponse(ModelState));

			var response = await _sensorService.CreateSensor(sensor);
			return StatusCode((int)response.StatusCode, response);
		}
		[HttpGet("GetSensorById")]
		public async Task<IActionResult> GetSensorById(string sensorId)
		{
			if (!ModelState.IsValid)
				return BadRequest(APIResponse.InvalidValidationResponse(ModelState));

			var response = await _sensorService.GetSensor(sensorId);
			return StatusCode((int)response.StatusCode, response);
		}
		[HttpGet("GetAllSensors")]
		public async Task<IActionResult> GetAllSensors()
		{
			if (!ModelState.IsValid)
				return BadRequest(APIResponse.InvalidValidationResponse(ModelState));

			var response = await _sensorService.GetAllSensor();
			return StatusCode((int)response.StatusCode, response);
		}
		[HttpGet("GetDashboardCount")]
		public async Task<IActionResult> GetDashboardCount()
		{
			if (!ModelState.IsValid)
				return BadRequest(APIResponse.InvalidValidationResponse(ModelState));

			var response = await _sensorService.GetDashboard();
			return StatusCode((int)response.StatusCode, response);
		}
	}
}

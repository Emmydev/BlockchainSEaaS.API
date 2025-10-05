using BlockchainSEaaS.Application.Services.Interfaces;
using Lending.BLL.Contracts;
using Lending.BLL.Contracts.Response;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BlockchainSEaaS.API.Controllers
{
	[ApiController]
	[Route("[controller]")]
	public class DataConsumerController : Controller
	{
		private readonly ISensorService _sensorService;

		public DataConsumerController(ISensorService sensorService)
		{
			_sensorService = sensorService;
		}
		[HttpGet("GetReadings")]
		public async Task<IActionResult> GetAllSensorData(string? type, string? date, string? location)
		{
			if (!ModelState.IsValid)
				return BadRequest(APIResponse.InvalidValidationResponse(ModelState));
			
			var authorizationHeader = Request.Headers["Authorization"];
			if (string.IsNullOrEmpty(authorizationHeader))
			{
				var authResponse = new APIResponse<string> { StatusCode = HttpStatusCode.Unauthorized, Status = Codes.OtherErrors, Message = $"Authorization is missing in header" };
				return StatusCode((int)authResponse.StatusCode, authResponse);
			}
			var response = await _sensorService.GetReadings(date, type, location);
			return StatusCode((int)response.StatusCode, response);
		}
	}
}

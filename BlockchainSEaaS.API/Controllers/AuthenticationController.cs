using BlockchainSEaaS.Application.DTOs.Request;
using BlockchainSEaaS.Application.Services.Interfaces;
using Lending.BLL.Contracts.Response;
using Microsoft.AspNetCore.Mvc;

namespace BlockchainSEaaS.API.Controllers
{
	[ApiController]
	[Route("[controller]")]
	public class AuthenticationController : Controller
	{
		private readonly IUserService _userService;

		public AuthenticationController(IUserService userService)
		{
			_userService = userService;
		}
		[HttpPost("Login")]
		public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
		{
			if (!ModelState.IsValid)
				return BadRequest(APIResponse.InvalidValidationResponse(ModelState));

			var response = await _userService.LoginAsync(loginDto);
			return StatusCode((int)response.StatusCode, response);
		}
	}
}

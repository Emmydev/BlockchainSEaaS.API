using BlockchainSEaaS.API.Extensions;
using BlockchainSEaaS.Application.DTOs.Request;
using BlockchainSEaaS.Application.Services.Implementations;
using BlockchainSEaaS.Application.Services.Interfaces;
using Lending.BLL.Contracts.Response;
using Microsoft.AspNetCore.Mvc;

namespace BlockchainSEaaS.API.Controllers
{
	[ApiController]
	[Route("[controller]")]
	[RequireCustomHeaders]
	public class UserController : Controller
	{
		private readonly IUserService _userService;

		public UserController(IUserService userService)
		{
			_userService = userService;
		}
		[HttpPost("Register")]
		public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
		{
			if (!ModelState.IsValid)
				return BadRequest(APIResponse.InvalidValidationResponse(ModelState));

			var response = await _userService.RegisterAsync(registerDto);
			return StatusCode((int)response.StatusCode, response);
		}
		[HttpGet("GetAllUsers")]
		public async Task<IActionResult> GetAllUsers()
		{
			if (!ModelState.IsValid)
				return BadRequest(APIResponse.InvalidValidationResponse(ModelState));

			var response = await _userService.GetAllUsers();
			return StatusCode((int)response.StatusCode, response);
		}
		[HttpGet("GetUserByEmail")]
		public async Task<IActionResult> GetUserByEmail(string email)
		{
			if (!ModelState.IsValid)
				return BadRequest(APIResponse.InvalidValidationResponse(ModelState));

			var response = await _userService.GetUserByEmail(email);
			return StatusCode((int)response.StatusCode, response);
		}
	}
}

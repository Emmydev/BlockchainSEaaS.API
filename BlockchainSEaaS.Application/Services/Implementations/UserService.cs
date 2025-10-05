using BlockchainSEaaS.Application.DTOs.Request;
using BlockchainSEaaS.Application.DTOs.Response;
using BlockchainSEaaS.Application.Services.Interfaces;
using BlockchainSEaaS.Domain.Entities;
using BlockchainSEaaS.Domain.Interfaces;
using Lending.BLL.Contracts;
using Lending.BLL.Contracts.Response;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Application.Services.Implementations
{
	public class UserService : IUserService
	{
		private readonly IUserRepository _userRepository;
		private readonly IPasswordHasher<User> _passwordHasher;
		private readonly IJwtService _jwtService;

		public UserService(IUserRepository userRepository, IPasswordHasher<User> passwordHasher, IJwtService jwtService)
		{
			_userRepository = userRepository;
			_passwordHasher = passwordHasher;
			_jwtService = jwtService;
		}
		public async Task<APIResponse<UserDetails>> GetUserByEmail(string email)
		{
			try
			{
				var user = await _userRepository.GetUserByEmailAsync(email);
				if (user == null)
					return new APIResponse<UserDetails> { StatusCode = HttpStatusCode.NotFound, Status = Codes.InvalidInput, Message = "User not found!" };

				var userDetails = new UserDetails
				{
					Name = user.Name,
					Email = user.Email,
					Role = user.Role,
					CreatedAt = user.CreatedAt,
				};
				return new APIResponse<UserDetails> { StatusCode = HttpStatusCode.OK, Status = Codes.Successful, Message = "Successful", Result = userDetails };
			}
			catch (Exception ex)
			{
				return new APIResponse<UserDetails> { StatusCode = HttpStatusCode.InternalServerError, Message = "Error encountered while processing request!" };
			}
		}

		public async Task<APIResponse<AuthResponse>> LoginAsync(LoginDto login)
		{
			try
			{
				var user = await _userRepository.GetUserByEmailAsync(login.Email);
				if (user == null)
					return new APIResponse<AuthResponse> { StatusCode = HttpStatusCode.NotFound, Status = Codes.InvalidInput, Message = "User not found!" };

				var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, login.Password);
				if (result != PasswordVerificationResult.Success)
					return new APIResponse<AuthResponse> { StatusCode = HttpStatusCode.Unauthorized, Status = Codes.InvalidInput, Message = "Invalid password!" };

				var token = _jwtService.GenerateToken(user);
				var userDetails = new UserDetails
				{
					Email = user.Email,
					Name = user.Name,
					Role = user.Role,
					CreatedAt = user.CreatedAt

				};
				return new APIResponse<AuthResponse> { StatusCode = HttpStatusCode.OK, Status = Codes.Successful, Message = "Successful", Result = new AuthResponse { Token = token, Expiration = DateTime.Now.AddMinutes(120), UserDetails = userDetails } };
			}
			catch (Exception ex)
			{
				return new APIResponse<AuthResponse> { StatusCode = HttpStatusCode.InternalServerError, Status = Codes.OtherErrors, Message = "Error encountered while processing request!" };
			}
		}

		public async Task<APIResponse> RegisterAsync(RegisterDto register)
		{

			try
			{
				if (await _userRepository.GetUserByEmailAsync(register.Email) != null)
					return new APIResponse { StatusCode = HttpStatusCode.Conflict, Status = Codes.InvalidInput, Message = "Email already exist!" };

				var user = new User
				{
					Name = register.Name,
					Email = register.Email,
					UserName = register.Email,
					Role = register.Role
				};

				string password = "Password@123";
				var result = await _userRepository.CreateUserAsync(user, password);
				if (!result.Succeeded)
					return new APIResponse { Status = Codes.OtherErrors, StatusCode = HttpStatusCode.BadRequest, Message = "User registration failed!", Errors = result.Errors.Select(e => e.Description).ToArray() };

				return new APIResponse { StatusCode = HttpStatusCode.Created, Status = Codes.Successful, Message = "Successful" };
			}
			catch (Exception ex)
			{
				return new APIResponse<AuthResponse> { StatusCode = HttpStatusCode.InternalServerError, Status = Codes.OtherErrors, Message = "Error encountered while processing request!" };
			}
		}
		public async Task<APIResponse<List<UserDetails>>> GetAllUsers()
		{
			try
			{
				var user = await _userRepository.GetAllUsersAsync();
				if (user == null)
					return new APIResponse<List<UserDetails>> { StatusCode = HttpStatusCode.NotFound, Message = "User not found!" };

				var userDetails = user.Select(x => new UserDetails
				{
					Name = x.Name,
					Email = x.Email,
					Role = x.Role,
					CreatedAt = x.CreatedAt
				}).ToList();

				return new APIResponse<List<UserDetails>> { StatusCode = HttpStatusCode.OK, Message = "Successful", Result = userDetails };
			}
			catch (Exception ex)
			{
				return new APIResponse<List<UserDetails>> { StatusCode = HttpStatusCode.InternalServerError, Message = "Error encountered while processing request!" };
			}
		}

	}
}

using BlockchainSEaaS.Application.DTOs.Request;
using BlockchainSEaaS.Application.DTOs.Response;
using Lending.BLL.Contracts.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Application.Services.Interfaces
{
	public interface IUserService
	{
		Task<APIResponse> RegisterAsync(RegisterDto register);
		Task<APIResponse<AuthResponse>> LoginAsync(LoginDto login);
		Task<APIResponse<UserDetails>> GetUserByEmail(string email);
		Task<APIResponse<List<UserDetails>>> GetAllUsers();
	}
}

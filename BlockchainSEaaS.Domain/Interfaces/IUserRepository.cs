using BlockchainSEaaS.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Domain.Interfaces
{
	public interface IUserRepository
	{
		Task<User?> GetUserByEmailAsync(string email);
		Task<IdentityResult> CreateUserAsync(User user, string password);
		Task<List<User>> GetAllUsersAsync();
	}
}

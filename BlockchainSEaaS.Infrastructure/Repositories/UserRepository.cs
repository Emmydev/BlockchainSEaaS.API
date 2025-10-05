using BlockchainSEaaS.Domain.Entities;
using BlockchainSEaaS.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Infrastructure.Repositories
{
	public class UserRepository : IUserRepository
	{
		private readonly UserManager<User> _userManager;

		public UserRepository(UserManager<User> userManager)
		{
			_userManager = userManager;
		}
		public async Task<IdentityResult> CreateUserAsync(User user, string password)
		{
			return await _userManager.CreateAsync(user, password);
		}

		public async Task<User?> GetUserByEmailAsync(string email)
		{
			return await _userManager.Users.FirstOrDefaultAsync(u => u.Email == email);
		}
		public async Task<List<User>> GetAllUsersAsync()
		{
			return await _userManager.Users.ToListAsync();
		}
	}
}

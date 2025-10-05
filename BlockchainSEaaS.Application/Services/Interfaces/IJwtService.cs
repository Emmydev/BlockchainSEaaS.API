using BlockchainSEaaS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Application.Services.Interfaces
{
	public interface IJwtService
	{
		string GenerateToken(User user);
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Application.DTOs.Response
{
	public class AuthResponse
	{
		public string Token { get; set; }
		public DateTime Expiration { get; set; }
		public UserDetails UserDetails { get; set; }
	}
}

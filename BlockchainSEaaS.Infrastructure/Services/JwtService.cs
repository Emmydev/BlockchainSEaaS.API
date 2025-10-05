using BlockchainSEaaS.Application.Services.Interfaces;
using BlockchainSEaaS.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Infrastructure.Services
{
	public class JwtService : IJwtService
	{
		private readonly IConfiguration _configuration;
		private readonly ILogger<JwtService> _logger;

		public JwtService(IConfiguration configuration, ILogger<JwtService> logger)
		{
			_configuration = configuration;
			_logger = logger;
		}
		public string GenerateToken(User user)
		{
			try
			{
				var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
				var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

				var claims = new[]
				{
				   new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
				   new Claim(JwtRegisteredClaimNames.Email, user.Email),
				   new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
				   new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
			   };

				var token = new JwtSecurityToken(
				issuer: _configuration["Jwt:Issuer"],
				audience: _configuration["Jwt:Audience"],
				claims: claims,
				expires: DateTime.Now.AddMinutes(120),
				signingCredentials: credentials);

				var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
				return tokenString;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"Error encountered while generating token for user {user.Id}");
				throw new SecurityTokenException("Failed to generate security token");
			}
		}
	}
}

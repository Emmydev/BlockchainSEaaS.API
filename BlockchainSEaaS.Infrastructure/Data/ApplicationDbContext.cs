using BlockchainSEaaS.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainSEaaS.Infrastructure.Data
{
	public class ApplicationDbContext: IdentityDbContext<User, IdentityRole<Guid>, Guid>
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
		{
		}
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
			modelBuilder.Entity<User>().ToTable("Users");
			modelBuilder.Entity<User>(b =>
			{
				b.HasKey(u => u.Id);
				b.Property(u => u.Id).ValueGeneratedOnAdd();
			});
			modelBuilder.Entity<User>().HasIndex(u => u.UserName).IsUnique();
			modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
		}
		public DbSet<SensorData> SensorData { get; set; }
		public DbSet<Sensor> Sensor { get; set; }
	}
}

namespace BlockchainSEaaS.API.Extensions
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
	public class RequireCustomHeadersAttribute : Attribute
	{
	}
}

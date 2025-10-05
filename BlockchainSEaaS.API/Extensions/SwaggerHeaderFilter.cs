using BlockchainSEaaS.API.Extensions;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

public class SwaggerHeaderFilter : IOperationFilter
{
	public void Apply(OpenApiOperation operation, OperationFilterContext context)
	{
		// Only add headers if endpoint/class has [RequireCustomHeaders]
		var hasAttribute = context.MethodInfo.DeclaringType.GetCustomAttributes(true)
							 .OfType<RequireCustomHeadersAttribute>().Any()
						  || context.MethodInfo.GetCustomAttributes(true)
							 .OfType<RequireCustomHeadersAttribute>().Any();

		if (!hasAttribute) return;

		operation.Parameters ??= new List<OpenApiParameter>();

		operation.Parameters.Add(new OpenApiParameter
		{
			Name = "APIKey",
			In = ParameterLocation.Header,
			Required = false,
			Schema = new OpenApiSchema { Type = "string" },
			Description = "Secret Key"
		});
	}
}

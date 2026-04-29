using Server.Registry.Infrastructure;

namespace Server.API.Startup;

public static class ModulesConfiguration
{
	public static IServiceCollection RegisterModules(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		services.ConfigureRegistryModule(configuration);
		return services;
	}
}

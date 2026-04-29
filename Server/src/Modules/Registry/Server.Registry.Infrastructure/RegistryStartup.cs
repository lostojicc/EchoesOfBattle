using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Server.Registry.API.Public;
using Server.Registry.Core.Domain.RepositoryInterface;
using Server.Registry.Core.UseCases;
using Server.Registry.Infrastructure.FileSystem;
using Server.Registry.Infrastructure.FileSystem.Repositories;

namespace Server.Registry.Infrastructure;

public static class RegistryStartup
{
	public static IServiceCollection ConfigureRegistryModule(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		SetupCore(services);
		SetupInfrastructure(services, configuration);
		return services;
	}

	private static void SetupCore(IServiceCollection services)
	{
		services.AddScoped<IRunConfigurationService, RunConfigurationService>();
	}

	private static void SetupInfrastructure(
		IServiceCollection services,
		IConfiguration configuration)
	{
		services
			.AddOptions<RegistryFileSystemOptions>()
			.Bind(configuration.GetSection(RegistryFileSystemOptions.SectionName))
			.Validate(
				options => !string.IsNullOrWhiteSpace(options.RunConfigurationPath),
				$"{RegistryFileSystemOptions.SectionName}:RunConfigurationPath must be configured.");

		services.AddSingleton<IRunConfigurationRepository, JsonRunConfigurationRepository>();
	}
}

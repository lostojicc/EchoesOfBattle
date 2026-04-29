namespace Server.Registry.Infrastructure.FileSystem;

public class RegistryFileSystemOptions
{
	public const string SectionName = "Registry:FileSystem";

	public string RunConfigurationPath { get; set; } = RegistryFileSystemPaths.RunConfigurationPath;
}

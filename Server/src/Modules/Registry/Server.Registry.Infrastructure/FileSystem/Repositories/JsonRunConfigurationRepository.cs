using Microsoft.Extensions.Options;
using Server.Registry.Core.Domain;
using Server.Registry.Core.Domain.RepositoryInterface;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Server.Registry.Infrastructure.FileSystem.Repositories;

public class JsonRunConfigurationRepository : IRunConfigurationRepository
{
	private static readonly JsonSerializerOptions SerializerOptions = CreateSerializerOptions();

	private readonly RegistryFileSystemOptions _options;

	public JsonRunConfigurationRepository(IOptions<RegistryFileSystemOptions> options)
	{
		_options = options?.Value ?? throw new ArgumentNullException(nameof(options));
	}

	public async Task<RunConfiguration> Get(CancellationToken cancellationToken = default)
	{
		if (string.IsNullOrWhiteSpace(_options.RunConfigurationPath))
			throw new InvalidOperationException("Run configuration path is not configured.");

		var filePath = ResolvePath(_options.RunConfigurationPath);
		if (!File.Exists(filePath))
			throw new FileNotFoundException($"Run configuration file '{filePath}' was not found.", filePath);

		var json = await File.ReadAllTextAsync(filePath, cancellationToken);
		var configuration = JsonSerializer.Deserialize<RunConfiguration>(json, SerializerOptions);

		return configuration ?? throw new JsonException("Run configuration JSON could not be deserialized.");
	}

	private static JsonSerializerOptions CreateSerializerOptions()
	{
		var options = new JsonSerializerOptions(JsonSerializerDefaults.Web) {
			PropertyNameCaseInsensitive = true
		};

		options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
		return options;
	}

	private static string ResolvePath(string path)
	{
		var resolvedPath = Path.IsPathRooted(path)
			? path
			: Path.Combine(AppContext.BaseDirectory, path);

		return Path.GetFullPath(resolvedPath);
	}
}

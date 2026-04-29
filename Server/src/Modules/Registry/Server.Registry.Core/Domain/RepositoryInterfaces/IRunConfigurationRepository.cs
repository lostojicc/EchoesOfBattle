namespace Server.Registry.Core.Domain.RepositoryInterface {
	public interface IRunConfigurationRepository {
        Task<RunConfiguration> Get(CancellationToken cancellationToken = default);
    }
}

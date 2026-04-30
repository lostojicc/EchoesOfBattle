using System.Threading;
using System.Threading.Tasks;
using EchoesOfBattle.Client.Infrastructure.Api.DTOs;

namespace EchoesOfBattle.Client.Infrastructure.Api
{
    public interface IRunConfigurationApiClient
    {
        Task<RunConfigurationDto> GetRunConfiguration(CancellationToken cancellationToken = default);
    }
}

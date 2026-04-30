using System.Threading;
using System.Threading.Tasks;
using EchoesOfBattle.Client.Domain.Run;

namespace EchoesOfBattle.Client.Application.Run
{
    public interface IStartRunUseCase
    {
        Task<RunState> Execute(CancellationToken cancellationToken = default);
    }
}

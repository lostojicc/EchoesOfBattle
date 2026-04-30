using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EchoesOfBattle.Client.Domain.Run;
using EchoesOfBattle.Client.Infrastructure.Api;
using EchoesOfBattle.Client.Infrastructure.Api.DTOs;

namespace EchoesOfBattle.Client.Application.Run
{
    public sealed class StartRunUseCase : IStartRunUseCase
    {
        private readonly IRunConfigurationApiClient _runConfigurationApiClient;
        private readonly GameSession _gameSession;

        public StartRunUseCase(
            IRunConfigurationApiClient runConfigurationApiClient,
            GameSession gameSession)
        {
            _runConfigurationApiClient = runConfigurationApiClient ?? throw new ArgumentNullException(nameof(runConfigurationApiClient));
            _gameSession = gameSession ?? throw new ArgumentNullException(nameof(gameSession));
        }

        public async Task<RunState> Execute(CancellationToken cancellationToken = default)
        {
            var configuration = await _runConfigurationApiClient.GetRunConfiguration(cancellationToken);
            var runState = CreateInitialRunState(configuration);

            _gameSession.SetCurrentRun(runState);

            return runState;
        }

        private static RunState CreateInitialRunState(RunConfigurationDto configuration)
        {
            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration));
            }

            var learnedAbilities = new List<AbilityDto>(configuration.playerCharacter.abilities);
            var equippedAbilities = new List<AbilityDto>(configuration.playerCharacter.abilities);

            var playerProgress = new PlayerProgressState(
                currentLevel: 1,
                currentXp: 0,
                learnedAbilities: learnedAbilities,
                equippedAbilities: equippedAbilities);

            return new RunState(
                configuration,
                playerProgress,
                configuration.startingEncounterId,
                Array.Empty<string>());
        }
    }
}

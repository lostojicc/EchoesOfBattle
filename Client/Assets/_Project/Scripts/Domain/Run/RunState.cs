using System;
using System.Collections.Generic;
using EchoesOfBattle.Client.Infrastructure.Api.DTOs;

namespace EchoesOfBattle.Client.Domain.Run
{
    public sealed class RunState
    {
        public RunState(
            RunConfigurationDto configuration,
            PlayerProgressState playerProgress,
            string selectedEncounterId,
            IReadOnlyCollection<string> clearedEncounterIds)
        {
            Configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            PlayerProgress = playerProgress ?? throw new ArgumentNullException(nameof(playerProgress));

            if (string.IsNullOrWhiteSpace(selectedEncounterId))
            {
                throw new ArgumentException("Selected encounter ID is required.", nameof(selectedEncounterId));
            }

            SelectedEncounterId = selectedEncounterId;
            ClearedEncounterIds = new HashSet<string>(clearedEncounterIds ?? throw new ArgumentNullException(nameof(clearedEncounterIds)));
        }

        public RunConfigurationDto Configuration { get; }

        public PlayerProgressState PlayerProgress { get; }

        public string SelectedEncounterId { get; }

        public IReadOnlyCollection<string> ClearedEncounterIds { get; }
    }
}

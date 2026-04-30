using System;
using System.Collections.Generic;
using EchoesOfBattle.Client.Infrastructure.Api.DTOs;

namespace EchoesOfBattle.Client.Domain.Run
{
    public sealed class PlayerProgressState
    {
        public PlayerProgressState(
            int currentLevel,
            int currentXp,
            IReadOnlyList<AbilityDto> learnedAbilities,
            IReadOnlyList<AbilityDto> equippedAbilities)
        {
            if (currentLevel <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(currentLevel), "Current level must be positive.");
            }

            if (currentXp < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(currentXp), "Current XP cannot be negative.");
            }

            CurrentLevel = currentLevel;
            CurrentXp = currentXp;
            LearnedAbilities = new List<AbilityDto>(learnedAbilities ?? throw new ArgumentNullException(nameof(learnedAbilities)));
            EquippedAbilities = new List<AbilityDto>(equippedAbilities ?? throw new ArgumentNullException(nameof(equippedAbilities)));
        }

        public int CurrentLevel { get; }

        public int CurrentXp { get; }

        public IReadOnlyList<AbilityDto> LearnedAbilities { get; }

        public IReadOnlyList<AbilityDto> EquippedAbilities { get; }
    }
}

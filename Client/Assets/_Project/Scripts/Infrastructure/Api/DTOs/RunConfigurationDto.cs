using System;
using System.Collections.Generic;

namespace EchoesOfBattle.Client.Infrastructure.Api.DTOs
{
    [Serializable]
    public sealed class RunConfigurationDto
    {
        public string startingEncounterId = string.Empty;
        public CharacterDto playerCharacter = new CharacterDto();
        public List<int> xpNeededForLevelUp = new List<int>();
        public List<EncounterDto> encounters = new List<EncounterDto>();
    }

    [Serializable]
    public sealed class EncounterDto
    {
        public string id = string.Empty;
        public CharacterDto character = new CharacterDto();
        public int baseXP;
        public int recommendedLevel;
        public List<string> nextEncounterIds = new List<string>();
    }

    [Serializable]
    public sealed class CharacterDto
    {
        public string name = string.Empty;
        public List<StatsDto> statsByLevel = new List<StatsDto>();
        public List<AbilityDto> abilities = new List<AbilityDto>();
    }

    [Serializable]
    public sealed class StatsDto
    {
        public int health;
        public int attack;
        public int magic;
        public int defense;
    }

    [Serializable]
    public sealed class AbilityDto
    {
        public string name = string.Empty;
        public string description = string.Empty;
        public List<EffectDto> effects = new List<EffectDto>();
    }

    [Serializable]
    public sealed class EffectDto
    {
        public string kind = string.Empty;
        public EffectValueDto value = new EffectValueDto();
        public string target = string.Empty;
        public string affectedStat;
        public int duration;
    }

    [Serializable]
    public sealed class EffectValueDto
    {
        public int flat;
        public List<StatScalingDto> scalings = new List<StatScalingDto>();
    }

    [Serializable]
    public sealed class StatScalingDto
    {
        public string stat = string.Empty;
        public string source = string.Empty;
        public double percentage;
        public string operation = string.Empty;
    }
}

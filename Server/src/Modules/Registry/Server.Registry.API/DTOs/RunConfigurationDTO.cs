namespace Server.Registry.API.DTOs;

public class RunConfigurationDTO
{
	public string StartingEncounterId { get; set; } = string.Empty;
	public CharacterDTO PlayerCharacter { get; set; } = new();
	public List<int> XpNeededForLevelUp { get; set; } = [];
	public List<EncounterDTO> Encounters { get; set; } = [];
}

public class EncounterDTO
{
	public string Id { get; set; } = string.Empty;
	public CharacterDTO Character { get; set; } = new();
	public int BaseXP { get; set; }
	public int RecommendedLevel { get; set; }
	public List<string> NextEncounterIds { get; set; } = [];
}

public class CharacterDTO
{
	public string Name { get; set; } = string.Empty;
	public List<StatsDTO> StatsByLevel { get; set; } = [];
	public List<AbilityDTO> Abilities { get; set; } = [];
}

public class StatsDTO
{
	public int Health { get; set; }
	public int Attack { get; set; }
	public int Magic { get; set; }
	public int Defense { get; set; }
}

public class AbilityDTO
{
	public string Name { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public List<EffectDTO> Effects { get; set; } = [];
}

public class EffectDTO
{
	public string Kind { get; set; } = string.Empty;
	public EffectValueDTO Value { get; set; } = new();
	public string Target { get; set; } = string.Empty;
	public string? AffectedStat { get; set; }
	public int? Duration { get; set; }
}

public class EffectValueDTO
{
	public int Flat { get; set; }
	public List<StatScalingDTO> Scalings { get; set; } = [];
}

public class StatScalingDTO
{
	public string Stat { get; set; } = string.Empty;
	public string Source { get; set; } = string.Empty;
	public double Percentage { get; set; }
	public string Operation { get; set; } = string.Empty;
}

using Server.Registry.API.DTOs;
using Server.Registry.API.Public;
using Server.Registry.Core.Domain;
using Server.Registry.Core.Domain.RepositoryInterface;

namespace Server.Registry.Core.UseCases;

public class RunConfigurationService : IRunConfigurationService
{
	private readonly IRunConfigurationRepository _runConfigurationRepository;

	public RunConfigurationService(IRunConfigurationRepository runConfigurationRepository)
	{
		_runConfigurationRepository = runConfigurationRepository ?? throw new ArgumentNullException(nameof(runConfigurationRepository));
	}

	public async Task<RunConfigurationDTO> GetRunConfiguration(CancellationToken cancellationToken = default)
	{
		var runConfiguration = await _runConfigurationRepository.Get(cancellationToken);
		return Map(runConfiguration);
	}

	private static RunConfigurationDTO Map(RunConfiguration configuration)
	{
		return new RunConfigurationDTO {
			StartingEncounterId = configuration.StartingEncounterId,
			PlayerCharacter = Map(configuration.PlayerCharacter),
			XpNeededForLevelUp = configuration.XpNeededForLevelUp.ToList(),
			Encounters = configuration.Encounters.Select(Map).ToList()
		};
	}

	private static EncounterDTO Map(Encounter encounter)
	{
		return new EncounterDTO {
			Id = encounter.Id,
			Character = Map(encounter.Character),
			BaseXP = encounter.BaseXP,
			RecommendedLevel = encounter.RecommendedLevel,
			NextEncounterIds = encounter.NextEncounterIds.ToList()
		};
	}

	private static CharacterDTO Map(Character character)
	{
		return new CharacterDTO {
			Name = character.Name,
			StatsByLevel = character.StatsByLevel.Select(Map).ToList(),
			Abilities = character.Abilities.Select(Map).ToList()
		};
	}

	private static StatsDTO Map(Stats stats)
	{
		return new StatsDTO {
			Health = stats.Health,
			Attack = stats.Attack,
			Magic = stats.Magic,
			Defense = stats.Defense
		};
	}

	private static AbilityDTO Map(Ability ability)
	{
		return new AbilityDTO {
			Name = ability.Name,
			Description = ability.Description,
			Effects = ability.Effects.Select(Map).ToList()
		};
	}

	private static EffectDTO Map(Effect effect)
	{
		return new EffectDTO {
			Kind = effect.Kind.ToString(),
			Value = Map(effect.Value),
			Target = effect.Target.ToString(),
			AffectedStat = effect.AffectedStat?.ToString(),
			Duration = effect.Duration
		};
	}

	private static EffectValueDTO Map(EffectValue effectValue)
	{
		return new EffectValueDTO {
			Flat = effectValue.Flat,
			Scalings = effectValue.Scalings.Select(Map).ToList()
		};
	}

	private static StatScalingDTO Map(StatScaling scaling)
	{
		return new StatScalingDTO {
			Stat = scaling.Stat.ToString(),
			Source = scaling.Source.ToString(),
			Percentage = scaling.Percentage,
			Operation = scaling.Operation.ToString()
		};
	}
}

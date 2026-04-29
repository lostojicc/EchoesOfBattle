using Server.Registry.Core.Domain.Enum;
using System.Text.Json.Serialization;

namespace Server.Registry.Core.Domain {
	public class Effect {
		public EffectKind Kind { get; }
		public EffectValue Value { get; }
		public Target Target { get; }
		public Stat? AffectedStat { get; }
		public int? Duration { get; }

		[JsonConstructor]
		public Effect(EffectKind kind, EffectValue value, Target target, Stat? affectedStat = null, int? duration = null) {
			EnsureDefined(kind, nameof(kind));
			EnsureDefined(target, nameof(target));

			if (value is null)
				throw new ArgumentNullException(nameof(value));

			if (affectedStat.HasValue)
				EnsureDefined(affectedStat.Value, nameof(affectedStat));

			var modifiesStat = kind is EffectKind.Buff or EffectKind.Debuff;
			if (modifiesStat && !affectedStat.HasValue)
				throw new ArgumentException("Affected stat is required for buffs and debuffs.", nameof(affectedStat));
			if (!modifiesStat && affectedStat.HasValue)
				throw new ArgumentException("Affected stat is only valid for buffs and debuffs.", nameof(affectedStat));

			if (duration.HasValue && duration.Value <= 0)
				throw new ArgumentOutOfRangeException(nameof(duration), "Duration must be greater than zero.");
			if (modifiesStat && !duration.HasValue)
				throw new ArgumentException("Duration is required for buffs and debuffs.", nameof(duration));

			Kind = kind;
			Value = value;
			Target = target;
			AffectedStat = affectedStat;
			Duration = duration;
		}

		private static void EnsureDefined<TEnum>(TEnum value, string paramName) where TEnum : struct, System.Enum {
			if (!System.Enum.IsDefined(value))
				throw new ArgumentOutOfRangeException(paramName, value, $"Unsupported {typeof(TEnum).Name} value.");
		}
	}
}

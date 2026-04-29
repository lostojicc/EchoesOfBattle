using System.Text.Json.Serialization;

namespace Server.Registry.Core.Domain {
	public class EffectValue {
		public int Flat { get; }
		public IReadOnlyList<StatScaling> Scalings { get; }

		[JsonConstructor]
		public EffectValue(int flat, IReadOnlyList<StatScaling>? scalings = null) {
			var copiedScalings = scalings?.ToArray() ?? Array.Empty<StatScaling>();
			if (copiedScalings.Any(scaling => scaling is null))
				throw new ArgumentException("Scalings cannot contain null values.", nameof(scalings));

			if (flat == 0 && copiedScalings.Length == 0)
				throw new ArgumentException("Effect value must include a flat value or at least one scaling.");

			Flat = flat;
			Scalings = copiedScalings;
		}
	}
}

using Server.Registry.Core.Domain.Enum;
using System.Text.Json.Serialization;

namespace Server.Registry.Core.Domain {
	public class StatScaling {
		public Stat Stat { get; }
		public Target Source { get; }
		public double Percentage { get; }
		public ScalingOp Operation { get; }

		[JsonConstructor]
		public StatScaling(Stat stat, Target source, double percentage, ScalingOp operation) {
			EnsureDefined(stat, nameof(stat));
			EnsureDefined(source, nameof(source));
			EnsureDefined(operation, nameof(operation));

			if (percentage == 0)
				throw new ArgumentOutOfRangeException(nameof(percentage), "Percentage cannot be zero.");

			Stat = stat;
			Source = source;
			Percentage = percentage;
			Operation = operation;
		}

		private static void EnsureDefined<TEnum>(TEnum value, string paramName) where TEnum : struct, System.Enum {
			if (!System.Enum.IsDefined(value))
				throw new ArgumentOutOfRangeException(paramName, value, $"Unsupported {typeof(TEnum).Name} value.");
		}
	}
}

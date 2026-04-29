using System.Text.Json.Serialization;

namespace Server.Registry.Core.Domain {
	public class Ability {
		public string Name { get; }
		public string Description { get; }
		public IReadOnlyList<Effect> Effects { get; }

		[JsonConstructor]
		public Ability(string name, string description, IReadOnlyList<Effect> effects) {
			if (string.IsNullOrWhiteSpace(name))
				throw new ArgumentException("Name cannot be empty.", nameof(name));
			if (string.IsNullOrWhiteSpace(description))
				throw new ArgumentException("Description cannot be empty.", nameof(description));
			if (effects is null || effects.Count == 0)
				throw new ArgumentException("Effects cannot be empty.", nameof(effects));
			if (effects.Any(effect => effect is null))
				throw new ArgumentException("Effects cannot contain null values.", nameof(effects));

			Name = name.Trim();
			Description = description.Trim();
			Effects = effects.ToArray();
		}
	}
}

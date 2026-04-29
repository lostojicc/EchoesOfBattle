using System.Text.Json.Serialization;

namespace Server.Registry.Core.Domain {
	public class Encounter {
		public string Id { get; }
		public Character Character { get; }
		public int BaseXP { get; }
		public int RecommendedLevel { get; }
		public IReadOnlyList<string> NextEncounterIds { get; }

		[JsonConstructor]
		public Encounter(
			string id,
			Character character,
			int baseXP,
			int recommendedLevel,
			IReadOnlyList<string>? nextEncounterIds = null) {
			if (string.IsNullOrWhiteSpace(id))
				throw new ArgumentException("Id cannot be empty.", nameof(id));
			if (character is null)
				throw new ArgumentNullException(nameof(character));
			if (baseXP <= 0)
				throw new ArgumentOutOfRangeException(nameof(baseXP), "Base XP must be greater than zero.");
			if (recommendedLevel <= 0)
				throw new ArgumentOutOfRangeException(nameof(recommendedLevel), "Recommended level must be greater than zero.");

			Id = id.Trim();
			Character = character;
			BaseXP = baseXP;
			RecommendedLevel = recommendedLevel;
			NextEncounterIds = NormalizeNextEncounterIds(nextEncounterIds);
		}

		private static IReadOnlyList<string> NormalizeNextEncounterIds(IReadOnlyList<string>? nextEncounterIds) {
			var normalizedIds = nextEncounterIds?.ToArray() ?? Array.Empty<string>();
			if (normalizedIds.Any(id => string.IsNullOrWhiteSpace(id)))
				throw new ArgumentException("Next encounter ids cannot contain empty values.", nameof(nextEncounterIds));

			var trimmedIds = normalizedIds
				.Select(id => id.Trim())
				.ToArray();

			if (trimmedIds.Distinct(StringComparer.Ordinal).Count() != trimmedIds.Length)
				throw new ArgumentException("Next encounter ids cannot contain duplicates.", nameof(nextEncounterIds));

			return trimmedIds;
		}
	}
}

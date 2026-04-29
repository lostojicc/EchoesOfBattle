using System.Text.Json.Serialization;

namespace Server.Registry.Core.Domain {
	public class RunConfiguration {
		public string StartingEncounterId { get; }
		public IReadOnlyList<Encounter> Encounters { get; }
		public Character PlayerCharacter { get; }
		public int[] XpNeededForLevelUp { get; }

		[JsonConstructor]
		public RunConfiguration(
			string startingEncounterId,
			IReadOnlyList<Encounter> encounters,
			Character playerCharacter,
			int[] xpNeededForLevelUp) {
			if (string.IsNullOrWhiteSpace(startingEncounterId))
				throw new ArgumentException("Starting encounter id cannot be empty.", nameof(startingEncounterId));
			if (encounters is null || encounters.Count == 0)
				throw new ArgumentException("Encounters cannot be empty.", nameof(encounters));
			if (playerCharacter is null)
				throw new ArgumentNullException(nameof(playerCharacter));
			if (xpNeededForLevelUp is null || xpNeededForLevelUp.Length == 0)
				throw new ArgumentException("XP needed for level up cannot be empty.", nameof(xpNeededForLevelUp));
			if (xpNeededForLevelUp.Any(xp => xp <= 0))
				throw new ArgumentOutOfRangeException(nameof(xpNeededForLevelUp), "XP thresholds must be greater than zero.");
			if (xpNeededForLevelUp.Distinct().Count() != xpNeededForLevelUp.Length)
				throw new ArgumentException("XP thresholds cannot contain duplicates.", nameof(xpNeededForLevelUp));

			var copiedEncounters = encounters.ToArray();
			if (copiedEncounters.Any(encounter => encounter is null))
				throw new ArgumentException("Encounters cannot contain null values.", nameof(encounters));

			var encounterIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (var encounter in copiedEncounters) {
				if (!encounterIds.Add(encounter.Id))
					throw new ArgumentException($"Encounter id '{encounter.Id}' is duplicated.", nameof(encounters));
			}

			var normalizedStartId = startingEncounterId.Trim();
			if (!encounterIds.Contains(normalizedStartId))
				throw new ArgumentException($"Starting encounter id '{normalizedStartId}' does not exist.", nameof(startingEncounterId));

			EnsureValidTransitions(copiedEncounters, encounterIds);
			EnsureReachability(normalizedStartId, copiedEncounters);

			StartingEncounterId = normalizedStartId;
			Encounters = copiedEncounters;
			PlayerCharacter = playerCharacter;
			XpNeededForLevelUp = xpNeededForLevelUp.ToArray();
		}

		private static void EnsureValidTransitions(
			IReadOnlyList<Encounter> encounters,
			HashSet<string> encounterIds) {
			foreach (var encounter in encounters) {
				foreach (var nextEncounterId in encounter.NextEncounterIds) {
					if (!encounterIds.Contains(nextEncounterId))
						throw new ArgumentException(
							$"Encounter '{encounter.Id}' contains a transition to unknown encounter '{nextEncounterId}'.",
							nameof(encounters));
				}
			}
		}

		private static void EnsureReachability(string startingEncounterId, IReadOnlyList<Encounter> encounters) {
			var encounterMap = encounters.ToDictionary(encounter => encounter.Id, StringComparer.Ordinal);
			var visited = new HashSet<string>(StringComparer.Ordinal);
			var queue = new Queue<string>();

			queue.Enqueue(startingEncounterId);
			visited.Add(startingEncounterId);

			while (queue.Count > 0) {
				var currentEncounterId = queue.Dequeue();
				foreach (var nextEncounterId in encounterMap[currentEncounterId].NextEncounterIds) {
					if (visited.Add(nextEncounterId)) {
						queue.Enqueue(nextEncounterId);
					}
				}
			}

			if (visited.Count == encounterMap.Count)
				return;

			var unreachableEncounters = encounterMap.Keys
				.Where(encounterId => !visited.Contains(encounterId))
				.OrderBy(encounterId => encounterId, StringComparer.Ordinal);

			throw new ArgumentException(
				$"All encounters must be reachable from '{startingEncounterId}'. Unreachable encounters: {string.Join(", ", unreachableEncounters)}.",
				nameof(encounters));
		}
	}
}

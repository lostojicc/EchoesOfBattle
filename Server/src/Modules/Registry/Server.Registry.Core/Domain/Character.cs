using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
namespace Server.Registry.Core.Domain {
	public class Character {
        public string Name { get; }
        public IReadOnlyList<Stats> StatsByLevel { get; }
        public IReadOnlyList<Ability> Abilities { get; }

        [JsonConstructor]
        public Character(string name, IReadOnlyList<Stats> statsByLevel, IReadOnlyList<Ability> abilities) {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.", nameof(name));

            StatsByLevel = EnsureNonEmpty(statsByLevel, nameof(statsByLevel));
            Abilities = EnsureNonEmpty(abilities, nameof(abilities));
            Name = name.Trim();
        }

        private static IReadOnlyList<T> EnsureNonEmpty<T>(IReadOnlyList<T>? values, string paramName) {
            if (values is null || values.Count == 0)
                throw new ArgumentException($"{paramName} cannot be empty.", paramName);

            var copiedValues = values.ToArray();
            if (copiedValues.Any(value => value is null))
                throw new ArgumentException($"{paramName} cannot contain null values.", paramName);

            return copiedValues;
        }
    }
}

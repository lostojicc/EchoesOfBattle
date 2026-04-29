using System.Text.Json.Serialization;

namespace Server.Registry.Core.Domain {
	public record Stats {
		public int Health { get; }
		public int Attack { get; }
		public int Magic { get; }
		public int Defense { get; }

		[JsonConstructor]
		public Stats(int health, int attack, int magic, int defense) {
			if (health <= 0)
				throw new ArgumentOutOfRangeException(nameof(health), "Health must be greater than zero.");
			if (attack < 0)
				throw new ArgumentOutOfRangeException(nameof(attack), "Attack cannot be negative.");
			if (magic < 0)
				throw new ArgumentOutOfRangeException(nameof(magic), "Magic cannot be negative.");
			if (defense < 0)
				throw new ArgumentOutOfRangeException(nameof(defense), "Defense cannot be negative.");

			Health = health;
			Attack = attack;
			Magic = magic;
			Defense = defense;
		}
	}
}

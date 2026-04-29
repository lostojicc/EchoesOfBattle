using Microsoft.Extensions.Options;
using Server.Registry.Infrastructure.FileSystem;
using Server.Registry.Infrastructure.FileSystem.Repositories;

namespace Server.Registry.Tests;

public class JsonRunConfigurationRepositoryTests
{
	[Fact]
	public async Task Get_WhenFileDoesNotExist_ThrowsFileNotFoundException()
	{
		var repository = CreateRepository(Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json"));

		await Assert.ThrowsAsync<FileNotFoundException>(() => repository.Get());
	}

	[Fact]
	public async Task Get_WhenEncounterIdsAreDuplicated_ThrowsArgumentException()
	{
		var filePath = await CreateJsonFileAsync(
			"""
			{
			  "startingEncounterId": "slime-1",
			  "encounters": [
			    {
			      "id": "slime-1",
			      "character": {
			        "name": "Slime",
			        "statsByLevel": [{ "health": 10, "attack": 1, "magic": 0, "defense": 0 }],
			        "abilities": [
			          {
			            "name": "Hit",
			            "description": "Hit",
			            "effects": [
			              {
			                "kind": "damage",
			                "value": { "flat": 1, "scalings": [] },
			                "target": "enemy"
			              }
			            ]
			          }
			        ]
			      },
			      "baseXP": 5,
			      "recommendedLevel": 1,
			      "nextEncounterIds": []
			    },
			    {
			      "id": "slime-1",
			      "character": {
			        "name": "Other Slime",
			        "statsByLevel": [{ "health": 12, "attack": 2, "magic": 0, "defense": 0 }],
			        "abilities": [
			          {
			            "name": "Hit",
			            "description": "Hit",
			            "effects": [
			              {
			                "kind": "damage",
			                "value": { "flat": 1, "scalings": [] },
			                "target": "enemy"
			              }
			            ]
			          }
			        ]
			      },
			      "baseXP": 6,
			      "recommendedLevel": 1,
			      "nextEncounterIds": []
			    }
			  ],
			  "playerCharacter": {
			    "name": "Knight",
			    "statsByLevel": [{ "health": 20, "attack": 5, "magic": 1, "defense": 2 }],
			    "abilities": [
			      {
			        "name": "Slash",
			        "description": "Slash",
			        "effects": [
			          {
			            "kind": "damage",
			            "value": { "flat": 4, "scalings": [] },
			            "target": "enemy"
			          }
			        ]
			      }
			    ]
			  },
			  "xpNeededForLevelUp": [10, 20]
			}
			""");

		var repository = CreateRepository(filePath);

		var exception = await Assert.ThrowsAsync<ArgumentException>(() => repository.Get());
		Assert.Contains("duplicated", exception.Message, StringComparison.OrdinalIgnoreCase);
	}

	[Fact]
	public async Task Get_WhenNextEncounterPointsToUnknownEncounter_ThrowsArgumentException()
	{
		var filePath = await CreateJsonFileAsync(
			"""
			{
			  "startingEncounterId": "slime-1",
			  "encounters": [
			    {
			      "id": "slime-1",
			      "character": {
			        "name": "Slime",
			        "statsByLevel": [{ "health": 10, "attack": 1, "magic": 0, "defense": 0 }],
			        "abilities": [
			          {
			            "name": "Hit",
			            "description": "Hit",
			            "effects": [
			              {
			                "kind": "damage",
			                "value": { "flat": 1, "scalings": [] },
			                "target": "enemy"
			              }
			            ]
			          }
			        ]
			      },
			      "baseXP": 5,
			      "recommendedLevel": 1,
			      "nextEncounterIds": ["ghost-404"]
			    }
			  ],
			  "playerCharacter": {
			    "name": "Knight",
			    "statsByLevel": [{ "health": 20, "attack": 5, "magic": 1, "defense": 2 }],
			    "abilities": [
			      {
			        "name": "Slash",
			        "description": "Slash",
			        "effects": [
			          {
			            "kind": "damage",
			            "value": { "flat": 4, "scalings": [] },
			            "target": "enemy"
			          }
			        ]
			      }
			    ]
			  },
			  "xpNeededForLevelUp": [10, 20]
			}
			""");

		var repository = CreateRepository(filePath);

		var exception = await Assert.ThrowsAsync<ArgumentException>(() => repository.Get());
		Assert.Contains("unknown encounter", exception.Message, StringComparison.OrdinalIgnoreCase);
	}

	[Fact]
	public async Task Get_WhenXpThresholdsContainNonPositiveValues_ThrowsArgumentOutOfRangeException()
	{
		var filePath = await CreateJsonFileAsync(
			"""
			{
			  "startingEncounterId": "slime-1",
			  "encounters": [
			    {
			      "id": "slime-1",
			      "character": {
			        "name": "Slime",
			        "statsByLevel": [{ "health": 10, "attack": 1, "magic": 0, "defense": 0 }],
			        "abilities": [
			          {
			            "name": "Hit",
			            "description": "Hit",
			            "effects": [
			              {
			                "kind": "damage",
			                "value": { "flat": 1, "scalings": [] },
			                "target": "enemy"
			              }
			            ]
			          }
			        ]
			      },
			      "baseXP": 5,
			      "recommendedLevel": 1,
			      "nextEncounterIds": []
			    }
			  ],
			  "playerCharacter": {
			    "name": "Knight",
			    "statsByLevel": [{ "health": 20, "attack": 5, "magic": 1, "defense": 2 }],
			    "abilities": [
			      {
			        "name": "Slash",
			        "description": "Slash",
			        "effects": [
			          {
			            "kind": "damage",
			            "value": { "flat": 4, "scalings": [] },
			            "target": "enemy"
			          }
			        ]
			      }
			    ]
			  },
			  "xpNeededForLevelUp": [10, 0]
			}
			""");

		var repository = CreateRepository(filePath);

		await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => repository.Get());
	}

	private static JsonRunConfigurationRepository CreateRepository(string filePath)
	{
		return new JsonRunConfigurationRepository(
			Options.Create(new RegistryFileSystemOptions {
				RunConfigurationPath = filePath
			}));
	}

	private static async Task<string> CreateJsonFileAsync(string json)
	{
		var filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");
		await File.WriteAllTextAsync(filePath, json);
		return filePath;
	}
}

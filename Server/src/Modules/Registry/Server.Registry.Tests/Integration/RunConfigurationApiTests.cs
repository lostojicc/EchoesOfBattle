using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace Server.Registry.Tests;

public class RunConfigurationApiTests : BaseRegistryIntegrationTest
{
	public RunConfigurationApiTests(RegistryTestFactory factory) : base(factory) { }

	[Fact]
	public async Task GetRunConfiguration_ReturnsOk_WithPayload()
	{
		var client = Factory.CreateClient();

		var response = await client.GetAsync("/api/run-configuration");

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);

		var payload = await response.Content.ReadFromJsonAsync<Server.Registry.API.DTOs.RunConfigurationDTO>();
		Assert.NotNull(payload);
		Assert.False(string.IsNullOrWhiteSpace(payload.StartingEncounterId));
		Assert.NotEmpty(payload.Encounters);
		Assert.NotNull(payload.PlayerCharacter);
		Assert.NotEmpty(payload.XpNeededForLevelUp);
	}
}

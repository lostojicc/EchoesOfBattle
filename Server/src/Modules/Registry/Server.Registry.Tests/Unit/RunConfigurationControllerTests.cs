using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Server.API.Controllers;
using Server.Registry.API.DTOs;
using Server.Registry.API.Public;

namespace Server.Registry.Tests;

public class RunConfigurationControllerTests
{
	[Fact]
	public async Task Get_WhenServiceThrows_ReturnsInternalServerError()
	{
		var service = new FailingRunConfigurationService();
		var controller = new RunConfigurationController(service, NullLogger<RunConfigurationController>.Instance);

		var result = await controller.Get(CancellationToken.None);

		var objectResult = Assert.IsType<ObjectResult>(result.Result);
		Assert.Equal(500, objectResult.StatusCode);
	}

	private sealed class FailingRunConfigurationService : IRunConfigurationService
	{
		public Task<RunConfigurationDTO> GetRunConfiguration(CancellationToken cancellationToken = default)
		{
			throw new InvalidOperationException("Boom");
		}
	}
}

using Microsoft.AspNetCore.Mvc;
using Server.Registry.API.DTOs;
using Server.Registry.API.Public;

namespace Server.API.Controllers;

[ApiController]
[Route("api/run-configuration")]
public class RunConfigurationController : ControllerBase
{
	private readonly ILogger<RunConfigurationController> _logger;
	private readonly IRunConfigurationService _runConfigurationService;

	public RunConfigurationController(
		IRunConfigurationService runConfigurationService,
		ILogger<RunConfigurationController> logger)
	{
		_runConfigurationService = runConfigurationService ?? throw new ArgumentNullException(nameof(runConfigurationService));
		_logger = logger ?? throw new ArgumentNullException(nameof(logger));
	}

	[HttpGet]
	public async Task<ActionResult<RunConfigurationDTO>> Get(CancellationToken cancellationToken)
	{
		try
		{
			var runConfiguration = await _runConfigurationService.GetRunConfiguration(cancellationToken);
			return Ok(runConfiguration);
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Failed to get run configuration.");
			return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
		}
	}
}

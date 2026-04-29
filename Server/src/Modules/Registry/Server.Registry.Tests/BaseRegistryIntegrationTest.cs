using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Server.Registry.Tests;

public class BaseRegistryIntegrationTest : IClassFixture<RegistryTestFactory>
{
	protected RegistryTestFactory Factory { get; }

	public BaseRegistryIntegrationTest(RegistryTestFactory factory)
	{
		Factory = factory;
	}

	protected static ControllerContext BuildContext(string id)
	{
		return new ControllerContext
		{
			HttpContext = new DefaultHttpContext
			{
				User = new ClaimsPrincipal(new ClaimsIdentity([
					new Claim("personId", id)
				]))
			}
		};
	}
}

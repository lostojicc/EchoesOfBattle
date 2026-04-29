namespace Server.Registry.Tests;

public class RegistryFixture : BaseRegistryIntegrationTest, IDisposable
{
	public RegistryFixture() : base(new RegistryTestFactory())
	{
	}

	public void Dispose()
	{
		Factory.Dispose();
	}
}

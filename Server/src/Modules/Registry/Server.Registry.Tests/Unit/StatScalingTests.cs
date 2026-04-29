using Server.Registry.Core.Domain;
using Server.Registry.Core.Domain.Enum;

namespace Server.Registry.Tests.Unit;

public class StatScalingTests
{
	[Fact]
	public void Constructor_WhenPercentageIsNegative_CreatesScaling()
	{
		var scaling = new StatScaling(Stat.Defense, Target.Enemy, -0.005, ScalingOp.Multiply);

		Assert.Equal(Stat.Defense, scaling.Stat);
		Assert.Equal(Target.Enemy, scaling.Source);
		Assert.Equal(-0.005, scaling.Percentage);
		Assert.Equal(ScalingOp.Multiply, scaling.Operation);
	}

	[Fact]
	public void Constructor_WhenPercentageIsZero_ThrowsArgumentOutOfRangeException()
	{
		Assert.Throws<ArgumentOutOfRangeException>(() =>
			new StatScaling(Stat.Attack, Target.Self, 0, ScalingOp.Multiply));
	}
}

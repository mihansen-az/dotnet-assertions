using Strata.Assertions.Tests.Support;

namespace Strata.Assertions.Tests;

public class BooleanAssertionsTests
{
  [Fact]
  public void Assertions_PassForMatchingValues()
  {
    true.Should().BeTrue();
    false.Should().BeFalse();
    true.Should().Be(true);
  }

  [Fact]
  public void Assertions_FailForOtherValues()
  {
    Expect.Failure(() => false.Should().BeTrue());
    Expect.Failure(() => true.Should().BeFalse());
    Expect.Failure(() => true.Should().Be(false));
  }
}

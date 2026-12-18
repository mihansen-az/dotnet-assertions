using Strata.Assertions.Tests.Support;

namespace Strata.Assertions.Tests;

public class ActionAssertionsTests
{
  [Fact]
  public void NotThrow_PassesWhenNothingIsThrown()
  {
    var act = () => { };

    act.Should().NotThrow();
  }

  [Fact]
  public void NotThrow_FailsWithTheExceptionTypeAndMessage()
  {
    Action act = () => throw new InvalidOperationException("boom");

    var failure = Expect.Failure(() => act.Should().NotThrow());

    Assert.Equal("Expected no exception, but InvalidOperationException was thrown: boom", failure.Message);
  }

  [Fact]
  public void Throw_AcceptsTheTypeOrADerivedType()
  {
    Action act = () => throw new ArgumentNullException("name");

    var assertions = act.Should().Throw<ArgumentException>();

    Assert.IsType<ArgumentNullException>(assertions.Which);
  }

  [Fact]
  public void Throw_FailsWhenNothingIsThrown()
  {
    var act = () => { };

    var failure = Expect.Failure(() => act.Should().Throw<InvalidOperationException>());

    Assert.Equal("Expected InvalidOperationException, but no exception was thrown", failure.Message);
  }

  [Fact]
  public void Throw_FailsWhenADifferentExceptionIsThrown()
  {
    Action act = () => throw new FormatException("bad format");

    var failure = Expect.Failure(() => act.Should().Throw<InvalidOperationException>());

    Assert.Equal("Expected InvalidOperationException, but FormatException was thrown: bad format", failure.Message);
  }
}

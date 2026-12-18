using Strata.Assertions.Tests.Models;

namespace Strata.Assertions.Tests;

public class ShouldExtensionsTests
{
  [Fact]
  public void Should_PicksTheMostSpecificAssertions()
  {
    Assert.IsType<BooleanAssertions>(true.Should());
    Assert.IsType<ComparableAssertions<int>>(42.Should());
    Assert.IsType<ComparableAssertions<DateTime>>(DateTime.UnixEpoch.Should());
    Assert.IsType<StringAssertions>("text".Should());
    Assert.IsType<CollectionAssertions<int>>(new List<int> { 1 }.Should());
    Assert.IsType<ObjectAssertions>(new Person().Should());
    Assert.IsType<ObjectAssertions>(((int?)null).Should());
    Assert.IsType<ActionAssertions>(new Action(() => { }).Should());
    Assert.IsType<ActionAssertions>(new Func<Task>(() => Task.CompletedTask).Should());
  }

  [Fact]
  public void Should_AwaitsAsynchronousActions()
  {
    Func<Task> act = async () =>
    {
      await Task.Yield();

      throw new InvalidOperationException("late");
    };

    act.Should().Throw<InvalidOperationException>().WithMessage("late");
  }
}

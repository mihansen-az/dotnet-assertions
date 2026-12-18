using Strata.Assertions.Tests.Support;

namespace Strata.Assertions.Tests;

public class ComparableAssertionsTests
{
  [Fact]
  public void Assertions_PassWhenTheComparisonHolds()
  {
    5.Should().Be(5);
    5.Should().NotBe(6);
    5.Should().BeGreaterThan(4);
    5.Should().BeGreaterThanOrEqualTo(5);
    5.Should().BeLessThan(6);
    5.Should().BeLessThanOrEqualTo(5);
    5.Should().BeInRange(5, 5);
    TimeSpan.FromMinutes(2).Should().BeInRange(TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(3));
  }

  [Fact]
  public void Assertions_FailWithTheValuesInTheMessage()
  {
    Expect.Failure(() => 5.Should().Be(6));
    Expect.Failure(() => 5.Should().NotBe(5));

    Assert.Equal("Expected a value greater than 5, but found 5", Expect.Failure(() => 5.Should().BeGreaterThan(5)).Message);
    Assert.Equal("Expected a value greater than or equal to 6, but found 5", Expect.Failure(() => 5.Should().BeGreaterThanOrEqualTo(6)).Message);
    Assert.Equal("Expected a value less than 5, but found 5", Expect.Failure(() => 5.Should().BeLessThan(5)).Message);
    Assert.Equal("Expected a value less than or equal to 4, but found 5", Expect.Failure(() => 5.Should().BeLessThanOrEqualTo(4)).Message);
  }

  [Theory]
  [InlineData(0)]
  [InlineData(11)]
  public void BeInRange_FailsOutsideTheRange(int value)
  {
    var failure = Expect.Failure(() => value.Should().BeInRange(1, 10));

    Assert.Equal($"Expected a value from 1 to 10, but found {value}", failure.Message);
  }
}

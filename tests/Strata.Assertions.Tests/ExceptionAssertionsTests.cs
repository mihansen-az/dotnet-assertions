using Strata.Assertions.Tests.Support;

namespace Strata.Assertions.Tests;

public class ExceptionAssertionsTests
{
  private static ExceptionAssertions<InvalidOperationException> Thrown(string message, Exception? inner = null)
  {
    Action act = () => throw new InvalidOperationException(message, inner);

    return act.Should().Throw<InvalidOperationException>();
  }

  [Theory]
  [InlineData("Claim 42 was rejected")]
  [InlineData("Claim * was rejected")]
  [InlineData("*rejected")]
  [InlineData("*")]
  public void WithMessage_MatchesExactlyOrByWildcard(string pattern) => Thrown("Claim 42 was rejected").WithMessage(pattern);

  [Theory]
  [InlineData("Claim 42")]
  [InlineData("claim 42 was rejected")]
  [InlineData("Claim (42) was rejected")]
  public void WithMessage_FailsWhenTheMessageDiffers(string pattern)
  {
    var failure = Expect.Failure(() => Thrown("Claim 42 was rejected").WithMessage(pattern));

    Assert.Equal($"Expected message \"{pattern}\", but found \"Claim 42 was rejected\"", failure.Message);
  }

  [Fact]
  public void Where_ChecksTheException()
  {
    var assertions = Thrown("first").Where(x => x.Message == "first").WithMessage("first");

    var failure = Expect.Failure(() => assertions.Where(x => x.Message == "second"));

    Assert.Equal("Expected InvalidOperationException to match the condition, but it did not: first", failure.Message);
  }

  [Fact]
  public void WithInnerException_ReturnsAssertionsAboutTheInnerException()
  {
    Thrown("outer", new FormatException("inner")).WithInnerException<FormatException>().WithMessage("inner");
  }

  [Fact]
  public void WithInnerException_FailsWhenTheInnerExceptionIsMissingOrDifferent()
  {
    var missing = Expect.Failure(() => Thrown("outer").WithInnerException<FormatException>());
    var different = Expect.Failure(() => Thrown("outer", new ArgumentException("inner")).WithInnerException<FormatException>());

    Assert.Equal("Expected inner exception FormatException, but found null", missing.Message);
    Assert.Equal("Expected inner exception FormatException, but found \"ArgumentException\"", different.Message);
  }
}

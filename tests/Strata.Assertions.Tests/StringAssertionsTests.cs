using Strata.Assertions.Tests.Support;

namespace Strata.Assertions.Tests;

public class StringAssertionsTests
{
  [Fact]
  public void Assertions_PassForMatchingStrings()
  {
    string? nothing = null;

    "Claim 42".Should().Be("Claim 42");
    "Claim 42".Should().NotBe("Claim 43");
    "Claim 42".Should().BeEquivalentTo("CLAIM 42");
    "Claim 42".Should().Contain("m 4");
    "Claim 42".Should().NotContain("43");
    "Claim 42".Should().StartWith("Claim");
    "Claim 42".Should().EndWith("42");
    "Claim 42".Should().Match(@"^Claim \d+$");
    "Claim 42".Should().NotBeNull();
    "Claim 42".Should().NotBeNullOrEmpty();
    "Claim 42".Should().NotBeNullOrWhiteSpace();
    string.Empty.Should().BeEmpty();
    nothing.Should().BeNull();
    nothing.Should().BeNullOrEmpty();
    " ".Should().BeNullOrWhiteSpace();
    nothing.Should().NotContain("x");
  }

  [Fact]
  public void Assertions_FailForOtherStrings()
  {
    Expect.Failure(() => "Claim".Should().Be("claim"));
    Expect.Failure(() => "Claim".Should().NotBe("Claim"));
    Expect.Failure(() => "Claim".Should().BeEquivalentTo("Clam"));
    Expect.Failure(() => "Claim".Should().Contain("CLAIM"));
    Expect.Failure(() => "Claim".Should().NotContain("lai"));
    Expect.Failure(() => "Claim".Should().StartWith("claim"));
    Expect.Failure(() => "Claim".Should().EndWith("M"));
    Expect.Failure(() => "Claim".Should().Match(@"^\d+$"));
    Expect.Failure(() => "Claim".Should().BeNull());
    Expect.Failure(() => ((string?)null).Should().NotBeNull());
  }

  [Fact]
  public void ContentAssertions_ShowTheActualValue()
  {
    Assert.Equal("Expected an empty string, but found null", Expect.Failure(() => ((string?)null).Should().BeEmpty()).Message);
    Assert.Equal("Expected an empty string, but found \"x\"", Expect.Failure(() => "x".Should().BeEmpty()).Message);
    Assert.Equal("Expected a null or empty string, but found \" \"", Expect.Failure(() => " ".Should().BeNullOrEmpty()).Message);
    Assert.Equal("Expected a null, empty or white-space string, but found \"x\"", Expect.Failure(() => "x".Should().BeNullOrWhiteSpace()).Message);
    Assert.Equal("Expected a string with content, but found \"\"", Expect.Failure(() => string.Empty.Should().NotBeNullOrEmpty()).Message);
    Assert.Equal("Expected a string with visible content, but found \" \"", Expect.Failure(() => " ".Should().NotBeNullOrWhiteSpace()).Message);
  }
}

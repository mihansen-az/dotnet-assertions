using Xunit;

namespace Strata.Assertions;

/// <summary>Assertions about a Boolean value.</summary>
public sealed class BooleanAssertions(bool actual)
{
  /// <summary>Asserts that the value equals <paramref name="expected"/>.</summary>
  public void Be(bool expected) => Assert.Equal(expected, actual);

  /// <summary>Asserts that the value is <see langword="false"/>.</summary>
  public void BeFalse() => Assert.False(actual);

  /// <summary>Asserts that the value is <see langword="true"/>.</summary>
  public void BeTrue() => Assert.True(actual);
}

using Xunit;

namespace Strata.Assertions;

/// <summary>Assertions about a comparable value such as a number, date or time span.</summary>
public sealed class ComparableAssertions<T>(T actual) where T : struct, IComparable<T>
{
  /// <summary>Asserts that the value equals <paramref name="expected"/>.</summary>
  public void Be(T expected) => Assert.Equal(expected, actual);

  /// <summary>Asserts that the value is greater than <paramref name="limit"/>.</summary>
  public void BeGreaterThan(T limit) => Failure.If(actual.CompareTo(limit) <= 0, $"Expected a value greater than {limit}, but found {actual}");

  /// <summary>Asserts that the value is greater than or equal to <paramref name="limit"/>.</summary>
  public void BeGreaterThanOrEqualTo(T limit) => Failure.If(actual.CompareTo(limit) < 0, $"Expected a value greater than or equal to {limit}, but found {actual}");

  /// <summary>Asserts that the value is between <paramref name="low"/> and <paramref name="high"/>, inclusive.</summary>
  public void BeInRange(T low, T high) => Failure.If(actual.CompareTo(low) < 0 || actual.CompareTo(high) > 0, $"Expected a value from {low} to {high}, but found {actual}");

  /// <summary>Asserts that the value is less than <paramref name="limit"/>.</summary>
  public void BeLessThan(T limit) => Failure.If(actual.CompareTo(limit) >= 0, $"Expected a value less than {limit}, but found {actual}");

  /// <summary>Asserts that the value is less than or equal to <paramref name="limit"/>.</summary>
  public void BeLessThanOrEqualTo(T limit) => Failure.If(actual.CompareTo(limit) > 0, $"Expected a value less than or equal to {limit}, but found {actual}");

  /// <summary>Asserts that the value does not equal <paramref name="unexpected"/>.</summary>
  public void NotBe(T unexpected) => Assert.NotEqual(unexpected, actual);
}

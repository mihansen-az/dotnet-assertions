using Xunit;

namespace Strata.Assertions;

/// <summary>Assertions about a string. Comparisons are ordinal unless the method says otherwise.</summary>
public sealed class StringAssertions(string? actual)
{
  /// <summary>Asserts that the string equals <paramref name="expected"/>.</summary>
  public void Be(string? expected) => Assert.Equal(expected, actual);

  /// <summary>Asserts that the string is empty. A <see langword="null"/> string fails.</summary>
  public void BeEmpty() => Failure.If(actual is not { Length: 0 }, $"Expected an empty string, but found {Failure.Format(actual)}");

  /// <summary>Asserts that the string equals <paramref name="expected"/>, ignoring case.</summary>
  public void BeEquivalentTo(string? expected) => Assert.Equal(expected, actual, ignoreCase: true);

  /// <summary>Asserts that the string is <see langword="null"/>.</summary>
  public void BeNull() => Assert.Null(actual);

  /// <summary>Asserts that the string is <see langword="null"/> or empty.</summary>
  public void BeNullOrEmpty() => Failure.If(!string.IsNullOrEmpty(actual), $"Expected a null or empty string, but found {Failure.Format(actual)}");

  /// <summary>Asserts that the string is <see langword="null"/>, empty or only white space.</summary>
  public void BeNullOrWhiteSpace() => Failure.If(!string.IsNullOrWhiteSpace(actual), $"Expected a null, empty or white-space string, but found {Failure.Format(actual)}");

  /// <summary>Asserts that the string contains <paramref name="expected"/>.</summary>
  public void Contain(string expected) => Assert.Contains(expected, actual, StringComparison.Ordinal);

  /// <summary>Asserts that the string ends with <paramref name="expected"/>.</summary>
  public void EndWith(string expected) => Assert.EndsWith(expected, actual, StringComparison.Ordinal);

  /// <summary>Asserts that the string matches the regular expression <paramref name="pattern"/>.</summary>
  public void Match(string pattern) => Assert.Matches(pattern, actual);

  /// <summary>Asserts that the string does not equal <paramref name="unexpected"/>.</summary>
  public void NotBe(string? unexpected) => Assert.NotEqual(unexpected, actual);

  /// <summary>Asserts that the string is not <see langword="null"/>.</summary>
  public void NotBeNull() => Assert.NotNull(actual);

  /// <summary>Asserts that the string is neither <see langword="null"/> nor empty.</summary>
  public void NotBeNullOrEmpty() => Failure.If(string.IsNullOrEmpty(actual), $"Expected a string with content, but found {Failure.Format(actual)}");

  /// <summary>Asserts that the string has at least one character that is not white space.</summary>
  public void NotBeNullOrWhiteSpace() => Failure.If(string.IsNullOrWhiteSpace(actual), $"Expected a string with visible content, but found {Failure.Format(actual)}");

  /// <summary>Asserts that the string does not contain <paramref name="unexpected"/>. A <see langword="null"/> string passes.</summary>
  public void NotContain(string unexpected) => Assert.DoesNotContain(unexpected, actual, StringComparison.Ordinal);

  /// <summary>Asserts that the string starts with <paramref name="expected"/>.</summary>
  public void StartWith(string expected) => Assert.StartsWith(expected, actual, StringComparison.Ordinal);
}

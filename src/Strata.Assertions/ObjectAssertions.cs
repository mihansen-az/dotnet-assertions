using Xunit;

namespace Strata.Assertions;

/// <summary>Assertions about any value that has no more specific assertions.</summary>
public sealed class ObjectAssertions(object? actual)
{
  /// <summary>Asserts that the value equals <paramref name="expected"/>.</summary>
  public void Be(object? expected) => Assert.Equal(expected, actual);

  /// <summary>Asserts that the value can be assigned to <typeparamref name="T"/>, and returns it as that type.</summary>
  public T BeAssignableTo<T>() => Assert.IsAssignableFrom<T>(actual);

  /// <summary>Asserts that the value has the same public members and values as <paramref name="expected"/>, comparing nested objects and collections too.</summary>
  public void BeEquivalentTo(object? expected) => Assert.Equivalent(expected, actual, strict: false);

  /// <summary>Asserts that the value is <see langword="null"/>.</summary>
  public void BeNull() => Assert.Null(actual);

  /// <summary>Asserts that the value is exactly <typeparamref name="T"/>, and returns it as that type.</summary>
  public T BeOfType<T>() => Assert.IsType<T>(actual);

  /// <summary>Asserts that the value does not equal <paramref name="unexpected"/>.</summary>
  public void NotBe(object? unexpected) => Assert.NotEqual(unexpected, actual);

  /// <summary>Asserts that the value is not <see langword="null"/>.</summary>
  public void NotBeNull() => Assert.NotNull(actual);
}

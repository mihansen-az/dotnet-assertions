namespace Strata.Assertions;

/// <summary>The <c>Should()</c> entry points. Overload resolution picks the most specific assertions for the value's type.</summary>
public static class ShouldExtensions
{
  /// <summary>Starts assertions about what an action throws.</summary>
  public static ActionAssertions Should(this Action action) => new(action);

  /// <summary>Starts assertions about what an asynchronous action throws. The action is awaited synchronously.</summary>
  public static ActionAssertions Should(this Func<Task> action) => new(() => action().GetAwaiter().GetResult());

  /// <summary>Starts assertions about a Boolean value.</summary>
  public static BooleanAssertions Should(this bool actual) => new(actual);

  /// <summary>Starts assertions about a collection.</summary>
  public static CollectionAssertions<T> Should<T>(this IEnumerable<T>? actual) => new(actual);

  /// <summary>Starts assertions about a comparable value such as a number, date or time span.</summary>
  public static ComparableAssertions<T> Should<T>(this T actual) where T : struct, IComparable<T> => new(actual);

  /// <summary>Starts assertions about any other value.</summary>
  public static ObjectAssertions Should(this object? actual) => new(actual);

  /// <summary>Starts assertions about a string.</summary>
  public static StringAssertions Should(this string? actual) => new(actual);
}

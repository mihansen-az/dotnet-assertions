using Xunit.Sdk;

namespace Strata.Assertions;

/// <summary>Raises assertion failures the same way xUnit's own asserts do, so test runners report them as failures rather than errors.</summary>
internal static class Failure
{
  public static FailException Because(string message) => FailException.ForFailure(message);

  public static string Format(object? value) => value switch
  {
    null => "null",
    string text => $"\"{text}\"",
    _ => $"{value}"
  };

  public static void If(bool failed, string message)
  {
    if (failed) { throw Because(message); }
  }
}

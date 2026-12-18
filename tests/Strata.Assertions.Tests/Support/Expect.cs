namespace Strata.Assertions.Tests.Support;

internal static class Expect
{
  public static XunitException Failure(Action assertion) => Assert.ThrowsAny<XunitException>(assertion);
}

namespace Strata.Assertions;

/// <summary>Assertions about what an action throws.</summary>
public sealed class ActionAssertions(Action action)
{
  /// <summary>Asserts that the action completes without throwing.</summary>
  public void NotThrow()
  {
    var exception = Run();

    Failure.If(exception is not null, $"Expected no exception, but {exception?.GetType().Name} was thrown: {exception?.Message}");
  }

  /// <summary>Asserts that the action throws <typeparamref name="TException"/> or a type derived from it, and returns assertions about that exception.</summary>
  public ExceptionAssertions<TException> Throw<TException>() where TException : Exception => Run() switch
  {
    TException thrown => new(thrown),
    null => throw Failure.Because($"Expected {typeof(TException).Name}, but no exception was thrown"),
    var other => throw Failure.Because($"Expected {typeof(TException).Name}, but {other.GetType().Name} was thrown: {other.Message}")
  };

  private Exception? Run()
  {
    try
    {
      action();
    }
    catch (Exception exception)
    {
      return exception;
    }

    return null;
  }
}

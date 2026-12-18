using System.Text.RegularExpressions;

namespace Strata.Assertions;

/// <summary>Assertions about an exception that was thrown. Each method returns the same assertions so checks can be chained.</summary>
public sealed class ExceptionAssertions<TException>(TException exception) where TException : Exception
{
  /// <summary>The exception that was thrown, for checks the methods below don't cover.</summary>
  public TException Which => exception;

  /// <summary>Asserts that the exception satisfies <paramref name="predicate"/>.</summary>
  public ExceptionAssertions<TException> Where(Func<TException, bool> predicate)
  {
    Failure.If(!predicate(exception), $"Expected {typeof(TException).Name} to match the condition, but it did not: {exception.Message}");

    return this;
  }

  /// <summary>Asserts that the inner exception is <typeparamref name="TInner"/> or derived from it, and returns assertions about the inner exception.</summary>
  public ExceptionAssertions<TInner> WithInnerException<TInner>() where TInner : Exception => exception.InnerException switch
  {
    TInner inner => new(inner),
    var other => throw Failure.Because($"Expected inner exception {typeof(TInner).Name}, but found {Failure.Format(other?.GetType().Name)}")
  };

  /// <summary>Asserts that the message matches <paramref name="pattern"/>, where <c>*</c> matches any text. Without a <c>*</c> the message must match exactly.</summary>
  public ExceptionAssertions<TException> WithMessage(string pattern)
  {
    var regex = "^" + Regex.Escape(pattern).Replace(@"\*", ".*", StringComparison.Ordinal) + "$";

    Failure.If(!Regex.IsMatch(exception.Message, regex, RegexOptions.Singleline), $"Expected message {Failure.Format(pattern)}, but found {Failure.Format(exception.Message)}");

    return this;
  }
}

using Xunit;

namespace Strata.Assertions;

/// <summary>Assertions about a collection. Apart from <see cref="BeNull"/> and <see cref="BeNullOrEmpty"/>, a <see langword="null"/> collection fails.</summary>
public sealed class CollectionAssertions<T>(IEnumerable<T>? actual)
{
  /// <summary>Asserts that the collection has no items.</summary>
  public void BeEmpty() => Assert.Empty(Items);

  /// <summary>Asserts that the collection has the same items as <paramref name="expected"/>, in any order, comparing the items by their members.</summary>
  public void BeEquivalentTo(IEnumerable<T> expected) => Assert.Equivalent(expected, Items, strict: true);

  /// <summary>Asserts that the collection is <see langword="null"/>.</summary>
  public void BeNull() => Assert.Null(actual);

  /// <summary>Asserts that the collection is <see langword="null"/> or has no items.</summary>
  public void BeNullOrEmpty() => Failure.If(actual?.Any() == true, $"Expected a null or empty collection, but found {actual?.Count()} items");

  /// <summary>Asserts that the collection contains <paramref name="expected"/>.</summary>
  public void Contain(T expected) => Assert.Contains(expected, Items);

  /// <summary>Asserts that the collection has exactly the items in <paramref name="expected"/>, in the same order.</summary>
  public void Equal(params T[] expected) => Assert.Equal(expected, Items);

  /// <summary>Asserts that the collection has <paramref name="expected"/> items.</summary>
  public void HaveCount(int expected)
  {
    var count = Items.Count();

    Failure.If(count != expected, $"Expected {expected} items, but found {count}");
  }

  /// <summary>Asserts that the collection does not contain <paramref name="unexpected"/>.</summary>
  public void NotContain(T unexpected) => Assert.DoesNotContain(unexpected, Items);

  /// <summary>Asserts that the collection has at least one item.</summary>
  public void NotBeEmpty() => Assert.NotEmpty(Items);

  /// <summary>Asserts that the collection is not <see langword="null"/>.</summary>
  public void NotBeNull() => Assert.NotNull(actual);

  /// <summary>Asserts that the collection has at least one item and every item satisfies <paramref name="predicate"/>.</summary>
  public void OnlyContain(Func<T, bool> predicate)
  {
    NotBeEmpty();

    var failing = Items.Where(x => !predicate(x)).Select(x => Failure.Format(x)).ToList();

    Failure.If(failing.Count > 0, $"Expected every item to match the condition, but these did not: {string.Join(", ", failing)}");
  }

  private IEnumerable<T> Items => actual ?? throw Failure.Because("Expected a collection, but found null");
}

using Strata.Assertions.Tests.Models;
using Strata.Assertions.Tests.Support;

namespace Strata.Assertions.Tests;

public class CollectionAssertionsTests
{
  private static readonly int[] Numbers = [1, 2, 3];

  [Fact]
  public void Assertions_PassForMatchingCollections()
  {
    List<int>? nothing = null;

    Numbers.Should().Equal(1, 2, 3);
    Numbers.Should().BeEquivalentTo([3, 1, 2]);
    Numbers.Should().Contain(2);
    Numbers.Should().NotContain(4);
    Numbers.Should().HaveCount(3);
    Numbers.Should().NotBeEmpty();
    Numbers.Should().NotBeNull();
    Numbers.Should().OnlyContain(x => x > 0);
    Array.Empty<int>().Should().BeEmpty();
    Array.Empty<int>().Should().BeNullOrEmpty();
    nothing.Should().BeNull();
    nothing.Should().BeNullOrEmpty();
  }

  [Fact]
  public void BeEquivalentTo_ComparesItemsByTheirMembers()
  {
    Person[] people = [new() { Name = "Ada", Age = 36 }, new() { Name = "Grace", Age = 45 }];

    people.Should().BeEquivalentTo([new() { Name = "Grace", Age = 45 }, new() { Name = "Ada", Age = 36 }]);

    Expect.Failure(() => people.Should().BeEquivalentTo([new() { Name = "Ada", Age = 36 }]));
  }

  [Fact]
  public void Assertions_FailForOtherCollections()
  {
    Expect.Failure(() => Numbers.Should().Equal(3, 2, 1));
    Expect.Failure(() => Numbers.Should().BeEquivalentTo([1, 2]));
    Expect.Failure(() => Numbers.Should().Contain(4));
    Expect.Failure(() => Numbers.Should().NotContain(2));
    Expect.Failure(() => Numbers.Should().BeEmpty());
    Expect.Failure(() => Numbers.Should().BeNull());
    Expect.Failure(() => Array.Empty<int>().Should().NotBeEmpty());
    Expect.Failure(() => ((int[]?)null).Should().NotBeNull());
  }

  [Fact]
  public void CountAndConditionAssertions_DescribeTheProblem()
  {
    Assert.Equal("Expected 2 items, but found 3", Expect.Failure(() => Numbers.Should().HaveCount(2)).Message);
    Assert.Equal("Expected a null or empty collection, but found 3 items", Expect.Failure(() => Numbers.Should().BeNullOrEmpty()).Message);
    Assert.Equal("Expected every item to match the condition, but these did not: 1, 3", Expect.Failure(() => Numbers.Should().OnlyContain(x => x == 2)).Message);
    Expect.Failure(() => Array.Empty<int>().Should().OnlyContain(x => x > 0));
  }

  [Fact]
  public void Assertions_FailClearlyOnANullCollection()
  {
    var failure = Expect.Failure(() => ((int[]?)null).Should().HaveCount(0));

    Assert.Equal("Expected a collection, but found null", failure.Message);
  }
}

using Strata.Assertions.Tests.Models;
using Strata.Assertions.Tests.Support;

namespace Strata.Assertions.Tests;

public class ObjectAssertionsTests
{
  [Fact]
  public void Assertions_PassForMatchingValues()
  {
    var person = new Person { Name = "Ada", Age = 36 };
    object? nothing = null;

    person.Should().Be(person);
    person.Should().NotBe(new Person());
    person.Should().NotBeNull();
    nothing.Should().BeNull();
    person.Should().BeEquivalentTo(new { Name = "Ada" });

    Assert.Same(person, person.Should().BeOfType<Person>());
    Assert.Same(person, person.Should().BeAssignableTo<object>());
  }

  [Fact]
  public void Assertions_FailForOtherValues()
  {
    var person = new Person { Name = "Ada", Age = 36 };

    Expect.Failure(() => person.Should().Be(new Person()));
    Expect.Failure(() => person.Should().NotBe(person));
    Expect.Failure(() => person.Should().BeNull());
    Expect.Failure(() => ((object?)null).Should().NotBeNull());
    Expect.Failure(() => person.Should().BeEquivalentTo(new { Name = "Grace" }));
    Expect.Failure(() => person.Should().BeOfType<object>());
    Expect.Failure(() => person.Should().BeAssignableTo<IDisposable>());
  }
}

# Strata.Assertions

Small, readable `Should()` assertions for xUnit, in the familiar FluentAssertions style, built on top of xUnit's own `Assert`.

```csharp
total.Should().BeGreaterThan(0);
claim.Status.Should().Be(ClaimStatus.Approved);
member.Email.Should().EndWith("@example.com");
claims.Should().HaveCount(3);
claims.Should().OnlyContain(x => x.Amount > 0);

act.Should().Throw<ValidationException>().WithMessage("Claim * was rejected");
```

> **Not published to NuGet.** This is reference code: clone the repo, or copy the source into your own solution and adapt it.

## Why it exists

I wrote this because FluentAssertions went to a paid license: version 8, released in 2025, requires a commercial license for commercial use. Rather than pay for it or rewrite every test in plain `Assert` calls, I replaced the part our tests actually used (equality, comparisons, strings, collections and exceptions) with the same `Should()` style. Existing tests keep compiling after swapping the `using`, with no license cost.

It's deliberately small: about 150 lines of code over nine files. Every failure is raised through xUnit (`Assert.*` or `FailException`), so test runners report a failed assertion with a clear message rather than an unexpected error.

This is a 2026 rewrite of a helper I first built at work. None of that code is included. It is not affiliated with FluentAssertions or Xceed.

## What's covered

| Value | Assertions |
|---|---|
| Any object | `Be`, `NotBe`, `BeNull`, `NotBeNull`, `BeEquivalentTo`, `BeOfType<T>`, `BeAssignableTo<T>` |
| `bool` | `Be`, `BeTrue`, `BeFalse` |
| Numbers, dates, times (any comparable struct) | `Be`, `NotBe`, `BeGreaterThan`, `BeGreaterThanOrEqualTo`, `BeLessThan`, `BeLessThanOrEqualTo`, `BeInRange` |
| `string` | `Be`, `NotBe`, `BeEquivalentTo` (ignores case), `BeEmpty`, `BeNull`, `NotBeNull`, `BeNullOrEmpty`, `NotBeNullOrEmpty`, `BeNullOrWhiteSpace`, `NotBeNullOrWhiteSpace`, `Contain`, `NotContain`, `StartWith`, `EndWith`, `Match` |
| Collections | `Equal` (same order), `BeEquivalentTo` (any order, items compared by members), `Contain`, `NotContain`, `HaveCount`, `BeEmpty`, `NotBeEmpty`, `BeNull`, `NotBeNull`, `BeNullOrEmpty`, `OnlyContain` |
| `Action`, `Func<Task>` | `NotThrow`, `Throw<T>` |
| A thrown exception | `WithMessage` (`*` wildcards), `WithInnerException<T>`, `Where`, `Which` |

`Should()` picks the most specific assertions for the value's type through ordinary overload resolution: a string gets string assertions, an `int` gets comparison assertions, and anything else gets object assertions.

## Differences from FluentAssertions

- String comparisons are ordinal. `BeEquivalentTo` on strings ignores case.
- There is no `And` chaining between assertions, except on exceptions, where each method returns the same assertions.
- Failure messages come from xUnit where an xUnit assert already exists, so they look like the rest of your test output.
- Asynchronous actions are awaited synchronously, which is fine in tests and avoids a separate `ThrowAsync` API.

## Building and testing

```
dotnet test
dotnet test --collect:"XPlat Code Coverage"
```

The tests cover **100% of lines and branches**, and check the exact failure messages.

## Related

- [dotnet-test-data-factory](https://github.com/mihansen-az/dotnet-test-data-factory): Bogus-based test data with xUnit attributes.
- [dotnet-structured-logging](https://github.com/mihansen-az/dotnet-structured-logging): structured logging that redacts PHI, PII and secrets.

## License

MIT

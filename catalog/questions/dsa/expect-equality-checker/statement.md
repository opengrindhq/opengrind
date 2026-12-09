Build a tiny checker, the kind a test library uses to compare a value with what was expected.

Implement the class `Expect`:

- `Expect(val)` creates a checker that holds the integer `val`.
- `to_be(other)` checks that `other` is the same integer as the held value. If it is, the check passes and returns `"true"`. If not, the check fails with the message `"Not Equal"`.
- `not_to_be(other)` checks that `other` is a different integer from the held value. If it is, the check passes and returns `"true"`. If not, the check fails with the message `"Equal"`.

A failed check reports its message, not `"false"`. In a test library a failed check would raise an error carrying that message. Here each method returns the message as text instead, so every method call gives back one of `"true"`, `"Not Equal"` or `"Equal"`. The messages are exact and case-sensitive.

Checks never change the held value. One checker may be asked many times, with either method, in any order, and each call is judged on its own.

The first call creates the checker. Every call after it is `to_be` or `not_to_be` on that checker. The constructor returns nothing, shown as `null`.

## Constraints

- Every `val` and `other` is an integer.
- `-10^9 <= val, other <= 10^9`
- `1 <= number of calls to to_be and not_to_be <= 10^4`

Build a tiny checker, the kind a test library uses to compare a value with what was expected.

Implement the class `Expect`:

- `Expect(val)` creates a checker that holds the integer `val`.
- `to_be(other)` checks that `other` is the same integer as the held value. If it is, the check passes and returns `"true"`. If not, the check fails with the message `"Not Equal"`.
- `not_to_be(other)` checks that `other` is a different integer from the held value. If it is, the check passes and returns `"true"`. If not, the check fails with the message `"Equal"`.

A failed check returns its message as text, never `"false"`. It does not raise an error. The messages are exact, including capital letters and the space.

Checks never change the held value. One checker may be asked many times, with either method, in any order.

The first call creates the checker and returns nothing, shown as `null`. Every later call is `to_be` or `not_to_be` on that checker.

<figure data-figure="question"></figure>

## Constraints

- Every `val` and `other` is an integer.
- `-10^9 <= val, other <= 10^9`
- `1 <= number of calls to to_be and not_to_be <= 10^4`

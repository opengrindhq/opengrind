You get three positive integers, `start`, `finish` and `limit`, and a string `s` that holds the digits of a positive integer.

A positive integer `x` is powerful when both of these hold:

- `x` ends with `s`. The number `s` itself, with nothing in front, ends with `s` too.
- Every digit of `x` is at most `limit`, not only the digits of `s`.

Return how many powerful integers there are from `start` to `finish`, both included.

<figure data-figure="question"></figure>

## Constraints

- `1 <= start <= finish <= 10^15`
- `1 <= limit <= 9`
- `s` has no leading zeros, and each of its digits is at most `limit`
- `s` has no more digits than `finish` does

A string of decimal digits is good when both rules hold:

- Every digit at an even index is an even digit: 0, 2, 4, 6 or 8.
- Every digit at an odd index is a prime digit: 2, 3, 5 or 7.

Indices start at 0, and the string may start with 0.

<figure data-figure="question"></figure>

Given an integer `n`, count the good strings of length `n`. The count can be very large, so return its remainder when divided by `1000000007`.

## Constraints

- `1 <= n <= 10^15`

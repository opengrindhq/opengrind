Count the strings of length `n` that use only the letters `a`, `b` and `c`. A string is valid when both of these hold:

- It has at most one `b`.
- It has at most two `c`'s.

There is no limit on `a`, and the letters can be in any order. The picture shows two valid strings of four letters, and two that each break one limit.

<figure data-figure="question"></figure>

Return the number of valid strings, modulo 1000000007.

## Constraints

- `1 <= n <= 3000`

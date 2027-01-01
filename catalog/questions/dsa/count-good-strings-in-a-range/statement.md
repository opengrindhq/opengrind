You are given two strings `s1` and `s2`, both of length `n`, and a piece `evil`.

A string is good when all of these hold:

- It has exactly `n` lowercase English letters.
- It is not before `s1` and not after `s2` in alphabetical order. Both `s1` and `s2` are in the range.
- It does not contain `evil` as a run of consecutive letters.

<figure data-figure="question"></figure>

Return the number of good strings, modulo `10^9 + 7`. If there are none, return 0.

## Constraints

- `1 <= n <= 500`
- `s1.length == s2.length == n`
- `s1` is the same as `s2` or comes before it in alphabetical order.
- `1 <= evil.length <= 50`, so `evil` can be longer than `n`.
- `s1`, `s2` and `evil` hold only lowercase English letters.

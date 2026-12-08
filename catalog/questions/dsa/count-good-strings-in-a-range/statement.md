Count the strings of length `n` that sit between `s1` and `s2` in alphabetical order, both ends included, and that do not contain `evil` as a run of consecutive letters. Call such a string good. Return the number of good strings, modulo 10^9 + 7.

Both `s1` and `s2` have length `n`, and `s1` comes before or at `s2` in alphabetical order.

## Constraints

- 1 <= `n` <= 500
- `s1.length` == `s2.length` == `n`
- `s1` is not after `s2` in alphabetical order
- 1 <= `evil.length` <= 50
- `s1`, `s2` and `evil` are made of lowercase English letters.

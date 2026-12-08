Scrambling a string `s` works like this:

- If `s` has one letter, it stays as it is.
- Otherwise, cut `s` into two non-empty pieces, `x` followed by `y`. Then either keep them in that order, giving `x` then `y`, or swap them, giving `y` then `x`.
- Scramble each of the two pieces the same way, on its own.

Two strings `s1` and `s2` of equal length are given. Return `True` when `s2` can be obtained from `s1` by scrambling, and `False` otherwise.

## Constraints

- `s1.length == s2.length`
- `1 <= s1.length <= 30`
- `s1` and `s2` consist of lowercase English letters.

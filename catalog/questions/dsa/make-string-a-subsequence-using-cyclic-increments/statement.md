You are given two strings, `str1` and `str2`. You may make one change to `str1`, or none at all. The change picks any group of positions in `str1` and shifts the letter at each one position forward through the alphabet. `a` turns into `b`, `b` into `c`, and so on, with `z` wrapping around to `a`.

Decide whether `str2` can be found as a subsequence of `str1` after that change. Return `true` or `false`.

A subsequence keeps the order of the original string but may drop some of its letters, possibly none.

## Constraints

- `1 <= str1.length <= 10^5`
- `1 <= str2.length <= 10^5`
- `str1` and `str2` contain only lowercase English letters.

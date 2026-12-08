Given a text `s` with `n` characters and a count `k`, a string `seq` repeats `k` times when `seq` written `k` times in a row, as one string, is a subsequence of `s`. A subsequence keeps the order of the letters it takes from `s` and may skip any of them.

Return the longest string that repeats `k` times in `s`. If several strings share the longest length, return the largest of them in alphabetical order. If no string repeats `k` times, return the empty string.

## Constraints

- 2 <= `n` <= 2000
- 2 <= `k` <= 2000
- `n` < `k` * 8
- `s` is made of lowercase English letters.

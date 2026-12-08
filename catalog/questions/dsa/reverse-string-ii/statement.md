Given a string `s` and an integer `k`, cut the string into blocks of `2k` letters, starting from the first letter. In each block, reverse its first `k` letters and leave the rest of the block as it is.

If the last block has fewer than `k` letters, reverse all of them. If it has at least `k` letters but fewer than `2k`, reverse only its first `k` letters.

Return the resulting string.

## Constraints

- `1 <= s.length <= 10^4`
- `s` contains only lowercase English letters.
- `1 <= k <= 10^4`

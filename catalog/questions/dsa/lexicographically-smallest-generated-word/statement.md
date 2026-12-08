You are given two strings. `str1` has length `n` and uses only the letters `T` and `F`. `str2` has length `m` and uses lowercase letters.

A word of length `n + m - 1` is good when, for every index `i` from `0` to `n - 1`:

- if `str1[i]` is `T`, the `m` letters starting at position `i` spell `str2` exactly;
- if `str1[i]` is `F`, the `m` letters starting at position `i` do not spell `str2`.

Return the smallest good word in dictionary order. If no good word exists, return an empty string.

## Constraints

- `1 <= n <= 10^4`, and `str1` has only `T` and `F`
- `1 <= m <= 500`, and `str2` has only lowercase English letters

You are given two strings, `s` of length `n` and `u` of length `m`, where `1 <= m <= n`.

A window is a substring of `s` of length `m`, starting at some position. A window matches when it equals `u`, or when swapping one pair of neighbouring letters inside it turns it into `u`. Swapping two equal neighbouring letters changes nothing, so a window equal to `u` still matches.

Count the matching windows and return the count. Two windows at different start positions count separately, even when they spell the same letters.

## Constraints

- `1 <= m <= n <= 200000`
- `s` and `u` contain only lowercase English letters.

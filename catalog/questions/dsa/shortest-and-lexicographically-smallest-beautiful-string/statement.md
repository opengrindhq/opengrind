Consider a string `s` made only of the digits `0` and `1`, along with a whole number `k`. Call a substring of `s` beautiful when it holds exactly `k` ones.

Find the shortest beautiful substring. If several beautiful substrings share that shortest length, return the one that comes first alphabetically. Return an empty string if `s` has no beautiful substring at all.

When comparing two strings of equal length, look at the first position where they differ. The string with a `0` in that position comes first.

## Constraints

- `1 <= s.length <= 100`
- `s` contains only the characters `0` and `1`.
- `1 <= k <= s.length`

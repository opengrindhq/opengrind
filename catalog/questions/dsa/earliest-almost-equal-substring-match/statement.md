You get two strings, `s` and `pattern`. Two strings of the same length are almost equal when you can change at most one letter in one of them to make them identical.

Return the smallest index `i` such that the piece of `s` that starts at `i` and has length `pattern.length` is almost equal to `pattern`. Return -1 if no such index exists. A piece here is a contiguous, non-empty run of letters from `s`.

## Constraints

- `1 <= pattern.length < s.length <= 10^5`
- `s` and `pattern` consist only of lowercase English letters.

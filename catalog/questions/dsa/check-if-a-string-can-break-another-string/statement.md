You are given two strings, `s1` and `s2`, of the same length.

Either string may be rearranged into any order of its letters. Say that a string `x` can break a string `y` (both of the same length) when, comparing them position by position in alphabetical order, every letter of `x` is at least as late in the alphabet as the letter of `y` at that position.

Return `true` if some rearrangement of `s1` can break some rearrangement of `s2`, or some rearrangement of `s2` can break some rearrangement of `s1`. Otherwise return `false`.

## Constraints

- `s1.length == s2.length`
- `1 <= s1.length <= 10^5`
- `s1` and `s2` contain only lowercase English letters.

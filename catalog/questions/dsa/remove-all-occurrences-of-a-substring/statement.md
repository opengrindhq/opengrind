You get two strings, `s` and `part`. Keep cutting `part` out of `s`. Each cut takes out the leftmost copy of `part` that is still in the text, and the characters on either side of it join up. Stop when `part` no longer appears in what is left.

Return what is left of `s`. If nothing is left, return the empty string.

## Constraints

- `1 <= s.length <= 1000`
- `1 <= part.length <= 1000`
- `s` and `part` contain only lowercase English letters.

You get two strings, `s` and `pattern`. Two strings of the same length are **almost equal** when changing at most one letter of one of them makes them identical. Strings that are already identical count too.

Look at every piece of `s` that is as long as `pattern`. A piece is a run of neighbouring letters. Return the smallest index where a piece that is almost equal to `pattern` starts. If there is none, return `-1`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= pattern.length < s.length <= 10^5`
- `s` and `pattern` contain only lowercase English letters.

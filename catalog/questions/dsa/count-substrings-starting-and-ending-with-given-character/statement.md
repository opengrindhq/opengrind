You get a string `s` and a lowercase letter `c`. Count the substrings of `s` that start with `c` and end with `c`.

A substring is one or more characters in a row from `s`. A single `c` counts, because it is both the first and the last character.

<figure data-figure="question"></figure>

Substrings at different positions count separately, even when their text is the same. If `c` is not in `s`, the answer is 0.

Return the count. It can be too big for a 32-bit integer.

## Constraints

- `1 <= s.length <= 10^5`
- `s` holds only lowercase English letters, and `c` is one lowercase English letter.

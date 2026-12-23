You are given a string `s` made only of the letters `a`, `b` and `c`. Count the substrings that hold at least one `a`, at least one `b` and at least one `c`, and return that count.

A substring is a run of letters that sit next to each other in `s`. All of `s` is one too.

<figure data-figure="question"></figure>

Count by position: two substrings that start or end at different places count as two, even when their letters are the same. If no substring holds all three letters, return `0`.

## Constraints

- `3 <= s.length <= 5 * 10^4`
- `s[i]` is `a`, `b` or `c`.

You are given a string `s` made of the characters `0` and `1`. It always starts with `1`.

A segment of ones is a group of `1`s that sit next to each other, with a `0` or an end of the string on each side. A single `1` can be a segment on its own.

<figure data-figure="question"></figure>

Return `true` if `s` has at most one segment of ones. Otherwise, return `false`.

## Constraints

- `1 <= s.length <= 100`
- Each character of `s` is `0` or `1`.
- `s[0]` is `1`.

You are given a string `s` made only of the characters `'0'` and `'1'`, and an integer `k`.

A substring is a run of neighbouring characters, at least one long. Call it good when it has at most `k` zeros, or at most `k` ones. One of the two is enough.

<figure data-figure="question"></figure>

Return how many substrings of `s` are good. Two equal substrings that sit at different places count as two.

## Constraints

- `1 <= s.length <= 50`
- `1 <= k <= s.length`
- `s` contains only `'0'` and `'1'`

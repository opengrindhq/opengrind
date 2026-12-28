You are given a string `s` of digits. A substring is a non-empty run of neighbouring characters of `s`.

A substring is balanced when every digit that appears in it appears the same number of times. Digits that don't appear are ignored.

<figure data-figure="question"></figure>

Return how many different balanced substrings `s` has. Substrings are compared as text. The same text at two places counts once, and `01` and `1` are different.

## Constraints

- `1 <= len(s) <= 200`
- `s` contains only the characters `0` to `9`

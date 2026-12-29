You are given a string `s` made only of the characters `0` and `1`.

A block is one or more equal characters side by side. In `0111001`, the longest block of 1s is `111`, and the longest block of 0s is `00`.

<figure data-figure="question"></figure>

Return `true` if the longest block of 1s is strictly longer than the longest block of 0s, and `false` otherwise. If a character never appears in `s`, its longest block has length 0.

## Constraints

- `1 <= s.length <= 100`
- Each character of `s` is `0` or `1`.

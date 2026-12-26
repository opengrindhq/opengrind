You are given a string `s` of lowercase English letters and an integer `k`. Count the substrings of `s` that contain exactly `k` different letters.

<figure data-figure="question"></figure>

A substring is a run of consecutive characters from `s`. Two substrings count as different if they start or end at different positions, even when their letters match.

Return the count, or 0 when no substring has `k` different letters. The answer can be larger than a 32-bit integer.

## Constraints

- `1 <= s.length <= 10^5`
- `1 <= k <= 26`
- `s` contains only the letters `a` to `z`

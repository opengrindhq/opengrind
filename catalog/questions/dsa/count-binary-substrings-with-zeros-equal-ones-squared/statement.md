You are given a string `s` made only of the characters `0` and `1`. Count its non-empty substrings in which the number of zeros equals the **square** of the number of ones.

For example, a substring with 2 ones must have exactly 2 × 2 = 4 zeros, in any order.

<figure data-figure="question"></figure>

A substring is made of consecutive characters of `s`. Substrings at different positions count separately, even when they read the same.

Return the count. If no substring fits, return 0.

## Constraints

- `1 <= s.length <= 20000`
- `s` contains only the characters `0` and `1`

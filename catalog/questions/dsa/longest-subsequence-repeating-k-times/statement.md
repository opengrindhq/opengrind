You are given a string `s` of `n` letters and a number `k`.

A subsequence of `s` is made by skipping any letters, or none, and keeping the rest in order. A string repeats `k` times when `k` copies of it, written one after another as a single string, form a subsequence of `s`.

<figure data-figure="question"></figure>

Return the longest string that repeats `k` times. If several share the longest length, return the one that comes last in alphabetical order. If no letter repeats `k` times, return the empty string.

## Constraints

- `2 <= n <= 2000`
- `2 <= k <= 2000`
- `n < 8 * k`
- `s` is made of lowercase English letters.

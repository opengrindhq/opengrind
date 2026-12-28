You are given a string `s` and an integer `k`. The string uses only the letters `a` to `e`.

A letter is *odd* in a substring when it appears there an odd number of times. Return how many substrings of `s` have exactly `k` odd letters. A letter that doesn't appear is not odd.

<figure data-figure="question"></figure>

A substring is one or more consecutive letters of `s`. If the same letters appear at two places, count each place.

The answer can be too large for a 32-bit integer.

## Constraints

- `1 <= s.length <= 10^5`
- `s` holds only the letters `a` to `e`
- `0 <= k <= 5`

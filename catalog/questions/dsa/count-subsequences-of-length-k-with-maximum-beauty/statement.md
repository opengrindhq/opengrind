Consider a lowercase string `s` together with a number `k`.

A valid subsequence uses exactly `k` positions of `s` and never repeats a letter: each letter in it appears once. Its beauty is the sum, over its letters, of how many times that letter appears in the whole string `s`.

Two valid subsequences are different when they use different positions, even if they spell the same letters.

Return how many valid subsequences have the largest beauty among all valid subsequences, modulo `10^9 + 7`. If no valid subsequence exists, return 0.

## Constraints

- `1 <= s.length <= 2 * 10^5`
- `1 <= k <= s.length`
- `s` has only lowercase English letters.

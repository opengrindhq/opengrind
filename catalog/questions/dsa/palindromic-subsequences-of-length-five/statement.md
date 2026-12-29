You are given a string `s` made only of digits. Count its subsequences of length 5 that are palindromes, meaning they read the same forwards and backwards.

A subsequence keeps some characters of `s` in their order and skips the rest. Two subsequences are different when they use different positions, even if they spell the same digits.

<figure data-figure="question"></figure>

The count can be very large, so return it modulo `10^9 + 7`. If there are none, return `0`.

## Constraints

- `1 <= s.length <= 10^4`
- `s` contains only the digits `0` to `9`.

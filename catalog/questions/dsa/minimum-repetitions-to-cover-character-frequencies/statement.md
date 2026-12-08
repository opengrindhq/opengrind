You are given a string `s` of lowercase English letters and an integer `n`.

Find a string `block` of length at most `n`. Write `block` back to back `x` times, so the result is `block` repeated `x` times. Every letter must appear in that result at least as often as it appears in `s`. The string `block` must contain every letter that appears in `s`.

Return the smallest possible `x`.

## Constraints

- `1 <= s.length <= 10^5`
- `1 <= n <= 10^5`
- `s` contains only lowercase English letters
- `n` is at least the number of different letters in `s`

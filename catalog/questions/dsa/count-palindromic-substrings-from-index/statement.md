You are given a string `s` of lowercase letters, a 1-based position `start` and a minimum length `min_len`.

Count the palindromic substrings of `s` that begin at position `start` and have length at least `min_len`. A substring is a contiguous, non-empty piece of `s`. A palindrome reads the same forwards and backwards. Substrings of different lengths count separately, even when they begin at the same position.

Return that count.

## Constraints

- `1 <= s.length <= 10^4`
- `s` contains only lowercase English letters
- `1 <= start <= s.length`
- `1 <= min_len <= s.length`

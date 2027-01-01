You are given a string `s`, a position `start` and a minimum length `min_len`. Positions are counted from 1.

Count the substrings of `s` that begin at position `start`, have at least `min_len` letters, and are palindromes. A substring is an unbroken piece of the string. A palindrome reads the same forwards and backwards, so a single letter is one.

<figure data-figure="question"></figure>

Return the count. Two substrings that end at different positions count separately. If none qualifies, return 0.

## Constraints

- `1 <= s.length <= 10^4`
- `s` contains only lowercase English letters
- `1 <= start <= s.length`
- `1 <= min_len <= s.length`

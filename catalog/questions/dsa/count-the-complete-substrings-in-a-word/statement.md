A word is a string of lowercase letters. A substring is a non-empty stretch of consecutive letters in the word. Two substrings at different positions count as different, even when they spell the same letters.

A substring is complete when both of these hold:

- Every letter in it appears exactly `k` times.
- Any two neighbouring letters in it are at most 2 apart in the alphabet. So `b` and `d` may sit next to each other, but `a` and `d` may not.

Return how many complete substrings the word has.

## Constraints

- `1 <= word.length <= 10^5`
- `word` contains only lowercase English letters.
- `1 <= k <= word.length`

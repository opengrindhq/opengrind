You are given a word of lowercase letters and a number `k`. Count its complete substrings.

A substring is a non-empty run of neighbouring letters in the word. It is complete when both of these hold:

- Every letter in it appears exactly `k` times in it.
- Any two neighbouring letters in it are at most 2 apart in the alphabet. So `b` and `d` may sit next to each other, but `a` and `d` may not.

<figure data-figure="question"></figure>

Substrings at different positions count separately, even when they spell the same letters. Return how many are complete, or 0 if none is.

## Constraints

- `1 <= word.length <= 10^5`
- `word` contains only lowercase English letters.
- `1 <= k <= word.length`

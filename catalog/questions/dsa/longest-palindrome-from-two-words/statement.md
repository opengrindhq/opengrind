You are given two strings, `word1` and `word2`. Pick some letters from `word1`, then some letters from `word2`, at least one from each. Letters may be skipped, but the ones you pick stay in order (a subsequence). Join the two picks, with the one from `word1` first.

Return the length of the longest palindrome you can build this way. A palindrome reads the same forwards and backwards. If you can't build one, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= word1.length, word2.length <= 1000`
- `word1` and `word2` contain only lowercase English letters.

Given two strings, `word1` and `word2`, build a new string in two steps. First, pick a non-empty subsequence of `word1`. Then pick a non-empty subsequence of `word2`. Join the two picks, with the piece from `word1` first.

Return the length of the longest palindrome you can build this way. If no palindrome can be built, return 0.

A subsequence keeps the order of the letters it takes, and it may skip letters. A palindrome reads the same forwards and backwards.

## Constraints

- `1 <= word1.length, word2.length <= 1000`
- `word1` and `word2` contain only lowercase English letters.

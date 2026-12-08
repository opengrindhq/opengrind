You are given two strings `word1` and `word2`, both made only of lowercase English letters.

A substring of `word1` is valid when its letters can be rearranged so that `word2` is a prefix of the result. That holds exactly when the substring has at least as many copies of each letter as `word2` does.

Count the valid substrings of `word1`. Substrings are counted by position, so two equal substrings at different places count twice.

Your solution must run in linear time in the length of `word1`.

## Constraints

- `1 <= word1.length <= 10^6`
- `1 <= word2.length <= 10^4`
- `word1` and `word2` contain only lowercase English letters

You get two strings, `word1` and `word2`, made only of lowercase English letters.

A substring of `word1` is **valid** when its letters can be rearranged so that the result begins with `word2`. So it must hold every letter of `word2`, as many times as `word2` does. Extra letters are fine, because they can go at the end.

Return how many substrings of `word1` are valid. Count them by position: two equal substrings at different places count twice. If none is valid, return 0.

<figure data-figure="question"></figure>

Your solution must run in time linear in the lengths of the two strings. The answer can be larger than a 32-bit integer.

## Constraints

- `1 <= word1.length <= 10^6`
- `1 <= word2.length <= 10^4`, and `word2` can be longer than `word1`
- `word1` and `word2` contain only lowercase English letters

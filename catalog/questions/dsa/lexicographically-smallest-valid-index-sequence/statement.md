You have two strings, `word1` and `word2`. Two strings are almost equal when they have the same length and you can change at most one letter in one of them to make them identical.

A valid sequence is a strictly increasing list of indices into `word1` with exactly `word2.length` entries, such that the letters at those indices, read in order, spell something almost equal to `word2`.

Give back the lexicographically smallest valid sequence as an array of indices. Compare two sequences the way a dictionary compares words: element by element as numbers, where the first place they differ decides and the smaller number wins. Compare the index arrays themselves, not the letters they spell. If no valid sequence exists, return an empty array.

## Constraints

- `1 <= word2.length < word1.length <= 3 * 10^5`
- `word1` and `word2` contain only lowercase English letters.

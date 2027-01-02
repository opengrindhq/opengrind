You have two strings, `word1` and `word2`. Two strings are almost equal when they have the same length and differ in at most one place.

A valid sequence is a strictly increasing list of `word2.length` indices into `word1`. The letters at those indices, read in order, must spell a string almost equal to `word2`.

<figure data-figure="question"></figure>

Return the lexicographically smallest valid sequence as an array of indices. To compare two sequences, find the first place where they differ: the one with the smaller index there is smaller. Compare the indices, not the letters they spell. If no valid sequence exists, return an empty array.

## Constraints

- `1 <= word2.length < word1.length <= 3 * 10^5`
- `word1` and `word2` contain only lowercase English letters.

You get two lowercase strings, `word1` and `word2`. A move picks one position in `word1` and one position in `word2`, then swaps the two letters found there.

You must make exactly one move, even when the two words already match. The two letters may be the same, and then the move changes nothing.

Return `true` if some move leaves both words with the same number of distinct letters. Otherwise return `false`. Copies of a letter count once, so `aab` has 2 distinct letters.

<figure data-figure="question"></figure>

## Constraints

- `1 <= word1.length, word2.length <= 10^5`
- `word1` and `word2` contain only lowercase English letters.

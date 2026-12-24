Two words are close when one can be turned into the other with any number of these moves, in any order. Either word may be changed.

- **Swap two positions:** exchange the letters at any two positions of a word. For example, `stop` can become `ptos`.
- **Exchange two letters everywhere:** choose two letters that both appear in the word, then change every occurrence of the first into the second and every occurrence of the second into the first. For example, `xxyz` can become `yyxz`.

Given `word1` and `word2`, return `true` if they are close, and `false` otherwise. The two words may have different lengths.

<figure data-figure="question"></figure>

## Constraints

- `1 <= word1.length, word2.length <= 10^5`
- `word1` and `word2` contain only lowercase English letters.

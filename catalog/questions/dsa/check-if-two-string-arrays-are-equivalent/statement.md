Two lists of lowercase words are given. A list stands for the text you get by joining its pieces in order, with nothing added between them. Where the pieces are cut is up to the list, so two lists with different pieces can still stand for the same text.

Return `true` if both lists stand for the same text, and `false` otherwise.

## Constraints

- `1 <= word1.length, word2.length <= 1000`
- `1 <= word1[i].length, word2[i].length <= 1000`
- The lengths of the pieces in `word1` add up to at most 1000, and the same holds for `word2`.
- Every piece is made only of lowercase letters.

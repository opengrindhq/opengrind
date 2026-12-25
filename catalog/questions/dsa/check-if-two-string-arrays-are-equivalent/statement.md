You get two lists of strings, `word1` and `word2`. Each string is a piece of text. Joining the pieces of a list in order, with nothing added between them, gives that list's full text.

Return `true` if both lists give the same full text, and `false` otherwise. The two lists may cut the text in different places, and may have different numbers of pieces.

<figure data-figure="question"></figure>

## Constraints

- `1 <= word1.length, word2.length <= 1000`
- `1 <= word1[i].length, word2[i].length <= 1000`
- The lengths of the pieces in `word1` add up to at most 1000, and the same holds for `word2`.
- Every piece is made only of lowercase letters.

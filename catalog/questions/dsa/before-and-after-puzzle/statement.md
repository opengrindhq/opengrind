You receive a collection of short texts. Each text is made of lowercase words, with one space between consecutive words and no leading or trailing spaces. Two texts at different indices can be joined, in either index order, when the final word of the first text matches the opening word of the second text. The first and second text are the order of the join, not their order in the list. The joined result is the first text followed by the second text without its opening word, so that shared word appears only once. Collect every distinct joined text and return them in ascending dictionary order. Return an empty list when no join is possible.

A text is never joined with itself, although identical texts at separate indices count as separate entries.

## Constraints

- `1 <= phrases.length <= 2000`
- Every text contains from 1 to 5 words.
- Every word has 1 to 8 lowercase letters.

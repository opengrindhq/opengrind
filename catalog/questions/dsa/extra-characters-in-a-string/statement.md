You are given a string `s` and a list of words called `dictionary`. Choose pieces of `s` that do not overlap, where every piece is a word from the dictionary. You may take any number of pieces, including none, and the same word may be used more than once. A letter of `s` that is not inside any piece is an extra letter.

<figure data-figure="question"></figure>

Return the fewest extra letters you can get, over all the ways to choose the pieces.

## Constraints

- `s` has between 1 and 50 letters.
- `dictionary` has between 1 and 50 words, and all the words are different.
- Each word has between 1 and 50 letters.
- `s` and every word use only the lowercase letters `a` to `z`.

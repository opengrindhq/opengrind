You get a string `s` of lowercase letters. A letter may appear more than once, and each one counts as its own piece.

Return a list with one word for each ordering of the pieces. An ordering uses every piece exactly once. A string of `n` letters has `n!` orderings: `n` times `n - 1`, and so on down to 1.

When letters repeat, two orderings can spell the same word. Keep both, so the word is in the list more than once. The words may come back in any order.

The picture below shows the second example. Its two a's are different pieces, so each word comes back twice.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 8`
- `s` contains only lowercase English letters.

You are given `board`, a grid of letters, and a string `word`. Return `true` if you can spell `word` on the board, and `false` if you can't.

Start on any cell. Each next letter must be in the cell directly above, below, left or right of the last one, never diagonal. You can't use the same cell twice in the word.

The same letter may appear in several cells. Upper and lower case are different letters: `A` does not match `a`.

<figure data-figure="question"></figure>

## Constraints

- `m == board.length` and `n == board[i].length`
- `1 <= m, n <= 6`
- `1 <= word.length <= 15`
- `board` and `word` contain only English letters, upper or lower case.

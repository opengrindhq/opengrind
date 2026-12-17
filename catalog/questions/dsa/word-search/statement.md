Given a grid of letters and a word, decide whether the word can be spelled out in the grid.

A word is spelled by a path of cells in which each cell is next to the one before it, sharing an edge. Moves go up, down, left or right, never diagonally. No cell may be used more than once on the same path.

Return `true` if such a path exists, and `false` otherwise. Letters are case-sensitive.

<figure data-figure="question"></figure>

## Constraints

- `m == board.length` and `n == board[i].length`
- `1 <= m, n <= 6`
- `1 <= word.length <= 15`
- `board` and `word` contain only English letters, upper or lower case.

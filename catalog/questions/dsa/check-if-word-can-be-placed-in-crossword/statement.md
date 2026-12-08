You are given a crossword as an `m` by `n` grid, `board`. Each cell holds a lowercase letter already filled in, a space `" "` for an open cell, or a `#` for a blocked cell.

You want to place `word` in one straight line of cells, running across a row or down a column, and it may go in either direction. The placement is valid when all of these hold:

- None of the cells it covers is blocked.
- Each covered cell is either open, or already holds the same letter that the word puts there.
- The cell just before the first letter and the cell just after the last letter, along that line, are each blocked or off the edge of the board. An open cell or a filled letter there is not allowed.

Return `true` if the word can be placed on the board, and `false` otherwise.

## Constraints

- `m == board.length` and `n == board[i].length`, with `1 <= m * n <= 2 * 10^5`
- Each cell of `board` is a space, `#`, or a lowercase English letter
- `1 <= word.length <= max(m, n)`
- `word` contains only lowercase English letters

An 8 by 8 board has one coin in each cell. `board[r][c]` is `1` for heads and `0` for tails. Cell `(r, c)` has the number `r * 8 + c`, so the cells are numbered 0 to 63, row by row.

The decoded value of a board is the bitwise XOR of the numbers of all cells showing heads. A board with no heads decodes to 0.

You are given a board and a number `secret`. Return the number of the one cell to flip so that the board decodes to `secret`. Flipping turns heads into tails, or tails into heads. If the board already decodes to `secret`, return -1.

<figure data-figure="question"></figure>

Every board has exactly one correct answer.

## Constraints

- `board` is 8 by 8, and every value is `0` or `1`
- `0 <= secret <= 63`

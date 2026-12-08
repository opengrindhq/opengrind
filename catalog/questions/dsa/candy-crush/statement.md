A board has `m` rows and `n` columns. Each cell holds a candy type, a number from 1 to 2000. The board you are given has no empty cells. Empty cells appear only as the board changes, and they are written `0`.

A candy is crushed when it is part of a line of three or more candies of its type, side by side or stacked. Clear the board by repeating these three steps:

1. Mark every candy that is part of such a line, using the board as it stands at the start of the round.
2. Clear every marked cell at the same time, so each one becomes empty.
3. In each column, candies above an empty cell fall down until they rest on a candy or on the bottom. Nothing enters from the top, so the empty cells stay at the top.

Stop when a round marks nothing. Return the board as it is then.

## Constraints

- `3 <= m, n <= 50`
- `1 <= board[i][j] <= 2000`

You are given a grid `board`. Each cell is either `X`, a ship cell, or `.`, water.

A battleship is a straight line of one or more ship cells, across one row or down one column. Every ship cell belongs to exactly one battleship. Two battleships never touch side to side or top to bottom, but they may meet at a corner.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

Return the number of battleships. If the board has no ship cells, return `0`.

## Constraints

- `m == board.length`
- `n == board[i].length`
- `1 <= m, n <= 200`
- `board[i][j]` is `X` or `.`.

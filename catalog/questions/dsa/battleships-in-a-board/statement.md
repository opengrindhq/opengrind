You are given a grid `board`. Each cell holds either `X`, a ship cell, or `.`, water.

A battleship is a straight line of one or more ship cells, lying either across a single row or down a single column. Two battleships never touch side to side: at least one water cell separates any two of them. Diagonal neighbours do not count as touching. Every ship cell belongs to exactly one battleship.

Return the number of battleships on the board.

## Constraints

- `m == board.length`
- `n == board[i].length`
- `1 <= m, n <= 200`
- `board[i][j]` is `X` or `.`.

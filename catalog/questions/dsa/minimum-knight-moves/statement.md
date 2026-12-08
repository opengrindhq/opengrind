A knight starts at the square `(0, 0)` of an endless chessboard. From any square, it can jump to the eight squares whose column and row offsets are `(1, 2)`, `(2, 1)` and their sign flips, so each jump looks like an L on the board.

You are given a target square `(x, y)`. Return the fewest moves the knight needs to reach it.

## Constraints

- `-300 <= x, y <= 300`
- `|x| + |y|` is at most `300`

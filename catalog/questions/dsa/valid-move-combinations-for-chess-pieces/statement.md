There is an 8 by 8 chessboard, with rows and columns numbered 1 to 8. You get `pieces`, a list of piece names, and `positions`, where `positions[i] = [r, c]` is the square the i-th piece stands on.

Each piece is a `rook`, a `bishop` or a `queen`:

- A rook moves in a straight line up, down, left or right.
- A bishop moves diagonally.
- A queen moves in a straight line, either up, down, left or right, or diagonally.

Every piece makes exactly one move. For a move, the piece picks a destination along one of its lines. The square it stands on is also a valid destination, and then the piece does not move. The piece travels toward its destination, one square per second, starting at second 0, and stops when it arrives. A piece that has stopped stays on its destination.

A combination picks one destination for every piece. A combination is invalid if, at any second, two or more pieces stand on the same square, including a square a piece passes through while travelling. Two pieces may swap squares in one second, because only whole seconds count.

Return the number of valid combinations.

## Constraints

- `1 <= pieces.length == positions.length <= 4`
- Each piece is `"rook"`, `"bishop"` or `"queen"`
- At most one queen is on the board
- `1 <= r, c <= 8` for every position
- No two pieces start on the same square

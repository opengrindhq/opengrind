There is an 8 by 8 chessboard, with rows and columns numbered 1 to 8. You get `pieces`, a list of piece names, and `positions`, where `positions[i] = [r, c]` is the square piece `i` starts on.

Each piece is a `rook`, a `bishop` or a `queen`:

- A rook moves up, down, left or right.
- A bishop moves diagonally.
- A queen moves in any of those eight directions.

Every piece picks one destination: any square of the board along one of its directions, or the square it already stands on. Other pieces don't block it.

<figure data-figure="question"></figure>

At second 0 all pieces start moving at once. Each goes straight toward its destination, one square per second, and stays there once it arrives.

A combination picks one destination for every piece. It is valid if no two pieces stand on the same square at any whole second, on the way or at the end. Two neighbouring pieces may swap squares, because only whole seconds count.

Return the number of valid combinations.

## Constraints

- `1 <= pieces.length == positions.length <= 4`
- Each piece is `"rook"`, `"bishop"` or `"queen"`
- At most one queen is on the board
- `1 <= r, c <= 8` for every position
- No two pieces start on the same square

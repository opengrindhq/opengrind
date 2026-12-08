You get a board as a grid of characters, eight rows by eight columns. Exactly one cell holds the white rook, written as R. Other cells hold a white bishop, written as B, a black pawn, written as p, or a dot for an empty square.

The rook moves in a straight line up, down, left or right, any number of squares. It cannot go past a piece, and it cannot leave the board. A rook can capture a pawn only if the pawn is the first piece the rook meets in one of those four directions.

Return the number of pawns the rook can capture in one move.

## Constraints

- board has 8 rows, and each row has 8 characters.
- Each character is R, B, p or a dot.
- There is exactly one R on the board.

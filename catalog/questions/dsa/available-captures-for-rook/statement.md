You get a chess board as a grid of characters. An `R` is the one white rook, a `B` is a white bishop, a `p` is a black pawn, and a dot is an empty square.

<figure data-figure="question"></figure>

In one move, the rook goes in a straight line up, down, left or right, over any number of empty squares. It cannot pass another piece, and it cannot leave the board. It can capture a pawn only if that pawn is the first piece it meets in its direction. It cannot capture a bishop, which is on its own side.

Return the number of pawns the rook can capture in one move. It may be 0.

## Constraints

- board has 8 rows, and each row has 8 characters.
- Each character is R, B, p or a dot.
- There is exactly one R on the board.

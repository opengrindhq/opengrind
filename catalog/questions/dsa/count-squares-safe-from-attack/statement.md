A king can be placed on any empty square of an `n` by `n` chessboard. Rows and columns are numbered from 0 to `n - 1`, and a square is written `[row, col]`.

Four kinds of piece stand on the board: knights, rooks, bishops and queens. Each kind is given as a list of `[row, col]` squares, and any list may be empty. No two pieces share a square.

The pieces attack as in chess:
- A knight attacks the squares it can jump to: two steps in one direction and one step sideways.
- A rook attacks along its row and its column.
- A bishop attacks along its diagonals.
- A queen attacks along its row, its column and its diagonals.

A rook, bishop or queen attack stops at the first piece it meets, so the squares behind that piece are not attacked by it. A knight is not stopped by anything.

Return the number of empty squares where a king would not be attacked by any of the pieces.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 1000`
- The four lists hold at most 1000 pieces in total.
- Every square is on the board, and no two pieces share a square.

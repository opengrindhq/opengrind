## Pattern

Start from one special cell and look outward along straight lines until something stops you.

## Key insight

On each line from the rook, only the first piece matters. A pawn there can be taken. A bishop there blocks the line and cannot be taken. Anything beyond the first piece is out of reach.

## Questions that lead there

1. Where is the rook, and how do you find it?
2. From the rook, what can it move to in one move?
3. What stops the rook along a line?
4. If the first piece is a bishop, what happens to the pawns behind it?
5. How do you walk one direction at a time without leaving the board?

## Traps

- **Counting every pawn in the line.** Ask whether a piece in between matters. Let them run `pawn-behind-pawn`.
- **Counting a bishop.** Ask whether the rook can take a bishop. Let them run `adjacent-bishop`.
- **No pieces to the sides.** When the rook is alone, the answer is zero. Let them run `lone-rook`.

## Prerequisites

- Two-dimensional arrays and row and column indices.
- Walking a line with a loop that checks the edge.

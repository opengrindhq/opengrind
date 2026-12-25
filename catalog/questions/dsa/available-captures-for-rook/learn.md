## Pattern

Simulation on a grid: start at one square and walk each direction, square by square, until something stops the walk.

## Key insight

In each direction, only the first piece matters, because the rook can't pass it. A pawn there is captured. A bishop there only stops the walk. Whatever stands behind that piece is out of reach.

## Questions that lead there

1. Show `question`. Which pawns are in the rook's row or column? Which of them can it really capture?
2. Why is the pawn at the left end of the row out of reach?
3. To check one pawn, which squares would you have to read? What if several pawns share the row?
4. Now start at the rook and go up. Which square ends your walk, and what do you do there?
5. Go left. What ends the walk this time, and does the count change?
6. Go down. There is no piece, so what ends the walk? Show `walks`, then step through it.
7. What are all the kinds of square a walk can come to? Say what to do at each one.
8. How can one loop serve all four directions?
9. What if the code counts every pawn in the row and column? Show `every-pawn`, then step through it.
10. What if it counts the first piece, whatever it is? Show `any-piece`, then step through it.
11. How many squares can the four walks read? Which part of the work reads more?

## Traps

- **Counting a pawn behind another piece.** Ask: "What stands between the rook and that pawn?" Let them run `pawn-behind-pawn`.
- **Counting a bishop.** Ask: "The walk has to stop here, but is it a capture?" Let them run `adjacent-bishop`.
- **Walking off the top or left edge.** Ask: "Which square does your code read for row -1?" In Python it reads the bottom row, so a pawn there is counted. Let them run `corner-rook`.
- **Ending all the walks at the first capture.** Ask: "Does a pawn on the right change what the rook can do going up?" Let them run `open-cross`.

## Prerequisites

- Two-dimensional arrays, with row and column numbers.
- A loop that stops at the edge of a grid.

## Pattern

Simulation: play the moves on a small board in order, and stop at the first one that fills a line.

## Key insight

Before a move no line is full, or the game would have ended. A move changes only the lines that hold its square. So after each move, only its row, its column and any diagonal it lies on need checking.

## Questions that lead there

1. Show `question`. Who placed the third mark, and how do you know?
2. How many lines can win on this board? Name them all.
3. One mark goes on the board. Which of those lines does it change?
4. How could one number say that a line is full of X, or full of O? Show `line-totals`, then step through it.
5. In that picture, why can row 0 never reach 3 or -3 once it holds both marks?
6. Could you do without the counts, and read the board itself? Which lines would you read after a move, and why is it safe to leave the rest?
7. Show `lines-checked`, then step through it. How many lines turn blue for an edge square, a corner and the centre?
8. Stop before the last step. The next move fills the board. Is the game a draw?
9. The moves have run out and no line is full. What decides between Draw and Pending?

## Traps

- **Deciding by counting moves.** The number of moves says who moved last. It can't say whether anyone has three in a line. Let them run `early-pending`.
- **Forgetting the diagonals.** Checking only rows and columns misses a diagonal win. Let them run `main-diagonal-trap`.
- **Forgetting the second diagonal.** The anti-diagonal runs from the top right to the bottom left, where row plus column is 2. Let them run `anti-diagonal-win`.
- **Calling a full board a draw.** The ninth move can also complete a line, and then that player wins. Let them run `last-move-win`.

## Prerequisites

- A grid stored as a list of rows, read by row and column.
- Telling odd from even turns with a remainder.

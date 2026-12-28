## Pattern

Simulation on a grid: keep the full state, a position, a facing and the changing cells, and update it once per move.

## Key insight

List the four ways to face in the order a right turn visits them. Then a right turn is one place on, a left turn is one place back, and both wrap round.

## Questions that lead there

1. Show `question`. What must you remember between one move and the next?
2. The ant faces east and turns right. Which way does it face now? And after another right turn?
3. If you number the ways in that order, what does a right turn do to the number? What does a left turn do?
4. The number is 0 and the ant turns left. Which number should come out, and how do you get it without going below zero?
5. Facing north, how do the row and the column change in one step? Where could you keep those changes for all four ways?
6. Show `back-to-start` and step through the first four moves. What does the middle cell hold when the ant gets back?
7. Now take the last step. Why does the ant turn the other way on the same cell?
8. What would happen if no cell were flipped? Show `never-flipped`, then step through it. When does it first go wrong?
9. When should the code check for the edge? Show `off-the-edge`, then step through it.
10. Most of the work is one loop. How long do 100,000 moves take, and what does the copy of the grid cost?

## Traps

- **Leaving out the flip.** Ask: "What does the ant find when it comes back to a cell?" Let them run `revisit-trap`.
- **Flipping before the read, or after the step.** Ask: "Which cell should change, and which value should decide the turn?" Let them run `example-1`.
- **Swapping the two turns.** Ask: "The ant reads a 1. Which hand does it turn toward?" Let them run `example-1`.
- **Stepping before turning.** Ask: "Which way does the ant face when it leaves the cell?" Let them run `example-2`.
- **Checking the edge only after the loop.** Ask: "The row is -1 and there are moves left. Which cell do you read next?" Let them run `all-zeros-top`.
- **Coming back in on the other side.** Ask: "Does taking the row modulo N match the rules?" Let them run `one-cell-zero`.

## Prerequisites

- Reading and writing cells of a 2D array by row and column.
- The remainder operator, for a number that wraps round.

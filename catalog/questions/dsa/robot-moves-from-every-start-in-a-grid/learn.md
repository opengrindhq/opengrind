## Pattern

Simulation: do exactly what the rules say, one move at a time, and stop where they say to stop.

## Key insight

Every walk begins on the same start cell, so each index is a small question of its own. Its count is the number of moves before the first one that lands off the grid.

## Questions that lead there

1. Show `question`. The robot carries out these moves from index 0. Where does it stand after each one?
2. Now begin at index 1. Which cell does the robot stand on before its first move?
3. Can we get the count for index 1 from the count for index 0? What is different about the two walks?
4. What do we need to remember during one walk? Two numbers for the cell, and one for the count.
5. How do we know that a move is not allowed? Say the check for the row, then for the column.
6. Show `move-by-move`, then step through it. Before each step, ask where the move lands.
7. At the first red cell, ask: "There are moves left, and one leads back inside. Do we try them?"
8. What if the code did try them? Show `comes-back`, then step through it.
9. Now that a walk is clear, what is the most work all of them can take? Show `every-start`, then step through it.
10. For 500 moves, how many cells does the triangle hold? Is that fast enough?

## Traps

- **Going on after the robot has left.** A later move can land inside again, and it must not count. Let them run `up-then-back`.
- **Forgetting to go back to the start cell.** Ask where the robot stands when index 1 begins. Let them run `right-stripe`: every count after the first comes out as 0.
- **Counting the move that leaves.** The count must go up only after the check. Let them run `one-cell-grid`, where the only move leaves the grid and the answer is 0.
- **Letting the robot stand on row n or column n.** The last row and column are one less than the size. Let them run `right-stripe`, where the first count comes out one too high.
- **Mixing up row and column.** The start is given as row, then column. Up and down change the row. Let them run `example-1`, where a swapped start gives 1 for index 0 instead of 4.

## Prerequisites

- Loops inside loops, and leaving the inner one early.
- Cells of a grid named by row and column, counted from 0 at the top left.

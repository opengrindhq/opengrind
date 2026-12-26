## Pattern

Simulation on a grid: start from the guards, walk each view until something blocks it, and count the cells never marked.

## Key insight

A guard's view covers every cell up to the first wall or guard. So one walk from the guard settles all of those cells at once. Only the nearest guard on one side can reach a cell in a given direction, so each cell is walked at most four times.

## Questions that lead there

1. Show `question`. Which cells does the top left guard see? What ends each of its views?
2. How would you decide whether one empty cell is seen? Show `cell-by-cell`, then step through it.
3. Compare the two empty cells in the top row between the corners. What does each of them walk over to find its guard?
4. In one row of 100,000 cells with a guard at one end, how many steps do all those looks take?
5. Where could you start instead, so that one walk settles many cells?
6. What should stop that walk, and what shouldn't? Show `view-by-view`, then step through it.
7. A view meets a cell that is seen already. Should it go on? Show `stops-early`, then step through it.
8. A view stops at another guard. Who covers the cells beyond it?
9. So how many times can one cell be walked in the same direction? And in all four?

## Traps

- **Stopping at a cell that is seen already.** Ask: "The first view crossed this cell going down. What does that say about the next cell along the row?" Let them run `marked-stop-trap`.
- **Looking through walls.** Ask: "Can the guard see the cell behind the wall?" Let them run `wall-trap`.
- **Looking only along the row.** Ask: "Which other ways does a guard look?" Let them run `vertical-trap`.

## Prerequisites

- Reading and writing a grid by row and column.
- Walking in a straight line until something stops you, without leaving the grid.
- Working out a cost by counting how often each cell is touched.

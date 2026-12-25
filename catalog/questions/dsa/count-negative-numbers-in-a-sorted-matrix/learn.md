## Pattern

A staircase walk. The rows and the columns are both sorted, so one marker that only moves left can follow the edge of the negatives down the whole grid.

## Key insight

A cell under a negative cell is negative too. So the place where a row's negatives start never moves right as you go down. Each row can begin where the row above stopped.

## Questions that lead there

1. Show `question`. How would you count the negatives with no cleverness at all? Show `every-cell`, then step through it.
2. How many looks is that for 100 rows and 100 columns?
3. Look at one row. If a cell is negative, what do you know about the cells to its right?
4. So what is the one thing you need to find in each row? How would you find it with few looks?
5. Show `each-row`, then step through it. Before each step, ask which cells the next look settles.
6. Each row starts from scratch. What does a negative cell tell you about the cell right below it?
7. So as you go down a row, which way can the start of the negatives move?
8. Where should a marker begin, so that it only ever moves one way?
9. Show `walk`, then step through it. Before each step, ask which cells are already known to be negative, and where the marker will stop.
10. The marker is on column 1 and there are 5 columns. How many negatives does this row have?
11. How many times can the marker move left in the whole grid? So how many looks are there at most?

## Traps

- **Counting rows, not cells.** Ask: "How much does a row with two negatives add?" Let them run `one-row-several-negatives`.
- **Adding only the cells the marker passes in this row.** Ask: "The marker didn't move in this row. Does the row have no negatives?" Let them run `repeated-negatives`.
- **Moving the marker off the grid and still reading.** Ask: "Where is the marker after a row that is all negative?" Let them run `all-negative-2x2`.
- **Counting zero.** Ask what the statement says about zero. Let them run `zero-cells`.
- **Stopping one row early.** Ask whether the loop reaches the bottom row. Let them run `last-row-negative`.

## Prerequisites

- Rows and columns of a grid, numbered from 0.
- Binary search on a sorted list, for the row-by-row approach.

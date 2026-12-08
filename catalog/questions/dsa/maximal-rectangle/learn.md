## Pattern

A grid of 0s and 1s, where the answer is the biggest block of 1s. Reduce each row to a list of heights, then solve the one-row problem again and again.

## Key insight

For a row used as the bottom edge, each column has a height: the number of 1s stacked straight up from that row. A rectangle with that bottom edge is a run of columns, and its height is the smallest height in the run. A stack of columns with rising heights finds, for each column, how far its height can stretch left and right. Each column is pushed and popped once, so one row costs linear time.

## Questions that lead there

1. If you fix the bottom row, what decides how tall a rectangle can be above a column?
2. For a run of columns, what sets the height of the rectangle they can hold together?
3. When a column is shorter than the one before it, which earlier columns can no longer grow wider?
4. Which columns are still open when the row ends, and what happens to them?
5. How many times is each column pushed and popped?

## Traps

- **Forgetting the last pass.** Blocks that reach the right edge are only measured after the row ends. Let them run `rising-edge`.
- **Off by one at the left edge.** A rectangle starts one column after the shorter column that stopped it. Let them run `best-inside`.
- **Trying every rectangle.** Ask how many rectangles a 200 by 200 grid has. Let them run `full-ones`, where the brute force is too slow.

## Prerequisites

- Reading a grid row by row.
- Stacks: push, pop, and peek.
- Heights that build up from one row to the next.

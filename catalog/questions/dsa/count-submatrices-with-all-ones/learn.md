## Pattern

Count by the bottom-right corner, one row at a time, with column heights and a stack that finds the nearest shorter column on the left.

## Key insight

The nearest shorter column splits the rectangles that end at a corner. After it, they fill a full block, height × width. From it leftwards, they are the rectangles that ended at that column, stretched over to the corner.

## Questions that lead there

1. Show `question`. How many rectangles does a 2 by 2 block of 1s hold? Count them by shape.
2. How would you count them all with no cleverness? Show `every-band`, then step through it.
3. How many rectangles does a 150 by 150 grid have?
4. If you fix the bottom-right corner, what is left to choose? Show `one-corner`, and let them say which cells work before the last stage.
5. What decides how high a rectangle can go in one column? How does that number change from one row to the next? Show `column-heights`, then step through it.
6. Go left from the corner. Which column is the first to get in the way? Show `split` up to the grid.
7. Between that column and the corner, how many top-left cells work? Show the new block.
8. Now take a rectangle that passes through the shorter column. Cut it off there. Where have you seen it before? Show the rest of `split`.
9. How can you find the nearest shorter column without walking left each time? Which columns can you forget?
10. Show `walk`, then step through it. Before each step in the last row, ask for the block and for what is carried.

## Traps

- **Counting only strips.** Runs along rows and down columns miss every block that is wide and tall. Let them run `two-by-two-block`: they get 8, not 9.
- **Carrying from the column next door.** Ask: "Is that column shorter than this one? Do its tall rectangles still fit here?" Let them run `staircase`: adding the corner's height to the neighbour's count gives 20, not 15.
- **Using the full width of the row.** The block starts after the shorter column. Let them run `one-row-run`: they get 7, not 4.
- **Forgetting what is carried.** The block alone misses the rectangles that pass through the shorter column. Let them run `example-4`: they get 19, not 23.
- **Not resetting a height at a 0.** Let them run `one-column-run`: they get 8, not 4.

## Prerequisites

- Walking a grid row by row.
- A stack: push, pop, and look at the top.
- Finding the nearest smaller value to the left in a list helps.

## Pattern

Dynamic programming on a grid: one number for each cell, worked out from three neighbours that are already finished.

## Key insight

Count each block at its bottom-right cell. At a 1, the largest block ending there is one more than the smallest of the three ending above, left and on the diagonal. Its side is also how many blocks end there.

## Questions that lead there

1. Show `question`. How many blocks are in a 2 by 2 square of 1s?
2. How would you count every block with no cleverness, and never count one twice? Show `every-corner`, then step through it.
3. When side 3 is checked, which cells were already read for side 2? What does that cost on a 300 by 300 grid of 1s?
4. Suppose we name a block by its bottom-right cell instead. Which cells are finished by the time we get there?
5. Show `three-blocks`, one block at a time. Before the last part, ask: with this cell added, what do the three blocks cover?
6. What if one of the three were smaller? How big could the new block be?
7. If the largest block ending at a cell has side 3, how many blocks end there?
8. What goes in the top row and the first column, and why? Show `walk`, then step through it.
9. The table is full. What do you do with its numbers?

## Traps

- **Ignoring the diagonal.** Ask: "Can a block of side 2 end here if the cell diagonally above and left is 0?" Let them run `hole-in-middle`.
- **Counting runs in each row.** Ask: "Is a row of five 1s five blocks, or more?" Let them run `row-of-ones`.
- **Trying every square.** Ask: "How many times is one cell read, over all the blocks that hold it?" Let them run `big-all-ones`.
- **Returning the largest number, not the sum.** Ask what the table's largest number tells you, and what the question wants. Let them run `example-1`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Taking the smallest of several values.

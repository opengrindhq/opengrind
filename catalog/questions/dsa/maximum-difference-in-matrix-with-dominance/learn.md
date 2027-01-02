## Pattern

Work out the largest value of every block that ends at the bottom-right corner, then look up one block for each cell. This is a suffix maximum on a grid, filled by dynamic programming.

## Key insight

A cell's partners are exactly the block that starts one step down and one step right. That block's largest value comes from three numbers: its first cell, the block that starts below it, and the block that starts to its right.

## Questions that lead there

1. Show `question`. The purple cell is subtracted. Why can't 1, 2, 3 or 5 be the first cell?
2. Fix the cell you subtract. Which of its partners do you want?
3. How would you find that partner with no cleverness? Show `every-pair`, then step through it.
4. Which cells were read more than once? About how many pairs is that for N = 100?
5. What shape do the partners of a cell always make, and which corner do they always reach?
6. Show `two-blocks` up to the second grid. You know the largest value of both blue blocks. What else do you need for the whole block?
7. Some cells are in both blocks. Does that spoil the largest value? Would it spoil a sum? Now show the whole block.
8. Which cell must be filled first? Show `fill`, then step through it.
9. The table is ready. Which entry does the cell at row c, column d read? Show `compare`, then step through it.
10. What goes wrong if each cell reads its own entry instead? Show `own-block`, then step through it.

## Traps

- **Comparing a cell with its own table entry.** Show the picture from the last question again. Ask: "Which cells does this block take in that the rules don't allow?" Let them run `all-negative` or `same-row-trap`.
- **Subtracting the smallest value from the largest.** Ask where the two cells sit. Let them run `example-1`: the rules allow 4, not 10.
- **Starting the best answer at 0.** Ask whether every difference could be negative. Let them run `decreasing`.
- **Filling the border with 0.** Ask what the corner's entry becomes when the corner is negative. Let them run `all-negative`.
- **Building a block only from its first cell and the block diagonally below it.** The rest of its first row and first column is lost. Let them run `mixed-signs`.

## Prerequisites

- Reading and writing a grid by row and column.
- Keeping the largest value seen so far.

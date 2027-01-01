## Pattern

Going straight to the cells of a grid's main diagonal by index, instead of searching the grid for them.

## Key insight

In row `i`, only column `i` can match. The cell `(i, i)` exists only while `i` is below both the number of rows and the number of columns, so stop at the smaller one.

## Questions that lead there

1. Show `question`. What do the green cells have in common?
2. How would you find them if you could only test one cell at a time? Show `scan`, then step through it.
3. In row 1, how many cells were tested, and how many could ever match?
4. You are about to start on row 2. Can you say which column to read before you look?
5. So one number gives both the row and the column. How many values should it take? Let them answer before showing anything.
6. If they say "one for each row", go back to the last row of `scan`. Which column would row 3 need?
7. What two things must exist for the cell `(i, i)` to exist?
8. So where does the loop stop? Show `walk`, then step through it.
9. What changes when the grid has more columns than rows? Show `wide`, then step through it.

## Traps

- **Looping over every row.** Ask: "Which column does the last row need?" Let them run `tall-trap`.
- **Looping over every column.** Ask the same about the last column of a wide grid. Let them run `example-4`.
- **Comparing the value with an index.** Keeping a cell when its value equals its row number mixes up what a cell holds and where it is. Let them run `example-1`.
- **Starting from the top-right corner.** That reads the other diagonal. Ask for the row and column numbers of the first cell they keep. Let them run `example-1`.

## Prerequisites

- Reading a cell of a grid as `grid[row][column]`.
- A loop over indices that starts at 0.

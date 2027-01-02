## Pattern

2D prefix sums to test each place, then a 2D difference array to count the stamps over each cell.

## Key insight

Copies are free and may overlap, so use every place that fits. Four stored totals say whether a place fits. Four marks write down its stamp. One sweep over the marks then gives the number of stamps over every cell, and an empty cell with none makes the answer false.

## Questions that lead there

1. Show `question`. Which empty cell looks hardest to cover, and why?
2. Is it ever useful to leave out a stamp that fits?
3. How would you solve it with no cleverness at all? Show `every-place`, then step through it.
4. On a 447 by 447 grid with a 100 by 100 stamp, how many cells does that visit?
5. To test a place, what single number do you need about the cells under the stamp?
6. Suppose you know the number of occupied cells from the top-left corner down to any cell. Show `totals`. Why is the pink part taken away once?
7. How do four of those totals give the count under one stamp? Show `test-places`, and work out the place at row 1, column 1 before stepping.
8. Every cell under a stamp gets the same 1. Suppose one mark counted in its own cell and every cell below it, right of it, or both. Where would you put a +1, and which cells come out wrong? Show `four-marks`.
9. What if the stamp ends at the last row or column? Show `write-marks`, and ask why its grid has a spare row and column.
10. You have only the marks now. How do you get the count of each cell? Show `add-up`. What does a 0 on an empty cell prove?

## Traps

- **Reading the totals one row and column short.** An occupied cell on the stamp's last row or column is missed. Let them run `one-row-with-occupied-end`.
- **Not adding the corner back.** The part above and the part to the left share a corner, so it is taken away twice. Let them run `occupied-top-left`.
- **Leaving out the fourth mark.** Ask what the cell past both edges counts. `occupied-top-left` catches this one too.
- **Overwriting a mark.** Two stamps can mark the same cell. Let them run `shared-mark-cells`.
- **Putting a −1 on the stamp's last row or column.** That cell is still covered, so the mark goes one past it. Let them run `example-2`.
- **Letting a stamp hang off the grid.** Let them run `stamp-too-tall`.

## Prerequisites

- Grids stored as a list of rows, with rows and columns numbered from 0.
- Prefix sums on a list: a running total that gives any stretch by one subtraction.

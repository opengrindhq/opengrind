## Pattern

A 2D difference array: write each rectangle as four marks at its corners, then add up the marks to get every count.

## Key insight

A mark counts in its own cell and in every cell below it, right of it, or both. A +1 at the top-left corner reaches too far. A −1 past the right edge and a −1 past the bottom edge stop it. They overlap past both edges, so a +1 there puts one back. Each query costs four writes, whatever its size.

## Questions that lead there

1. Show `question`. Which cell lies in both rectangles, and what will it hold at the end?
2. How would you do it with no cleverness at all? Show `paint`, then step through it.
3. How many writes does one query make if it covers a 500 by 500 grid? What about 10,000 of those?
4. Every write in one query adds the same 1. Suppose one mark counted in its own cell and everywhere below it, right of it, or both. Where would you put a +1 for the rectangle?
5. That +1 reaches too far. Show the first step of `four-marks`. Which cells are wrong, and where would a −1 fix the ones on the right?
6. After a −1 on the right and a −1 below, what does the bottom-right cell hold? Step through the rest of `four-marks`.
7. What if the rectangle ends in the last row or column? Show `place-marks`, and ask why its grid has a spare row and column.
8. Now you have only the marks. Which marks make up the count of one cell?
9. The counts above and to the left are already done. If you add them, which marks have you added twice? Show `one-count`.
10. Work out row 1 of the third example by hand, then step through `add-up` to check.
11. What goes wrong if the fourth mark is left out? Show `no-fourth-mark`.

## Traps

- **Leaving out the fourth mark.** Ask how many −1 marks reach the cell past both edges. Let them run `corner-block`.
- **Putting a −1 on the last row or column of the rectangle.** That cell is still covered, so the mark belongs one past it. Let them run `example-2`: the answer comes out wrong.
- **No spare row and column.** Ask where the marks go when a rectangle ends at the edge of the grid. Let them run `full-once`.
- **Overwriting a mark.** Two queries can mark the same cell, so a mark is added to what is there. Let them run `repeat-same`: the middle cell shows 1 where it should show 3.
- **Not taking off the count one up and one left.** The count above and the count on the left both hold it, so it is added twice. Let them run `example-1`.

## Prerequisites

- Grids stored as a list of rows, with rows and columns numbered from 0.
- Ranges that include both ends.
- Adding up a list from left to right while keeping the total so far.

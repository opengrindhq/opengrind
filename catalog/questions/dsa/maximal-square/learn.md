## Pattern

Dynamic programming on a grid: one number for each cell, worked out from three neighbours that are already finished.

## Key insight

Name each square by its bottom-right cell. At a 1, the largest square ending there has a side one more than the smallest of the three ending above, left and on the diagonal. A neighbour outside the grid counts as 0.

## Questions that lead there

1. Show `question`. What makes the blue cells a square, and could a bigger one fit?
2. How would you find the largest square with no cleverness at all? Show `every-corner`, then step through it.
3. When side 3 is checked, which cells were already read for side 2? What does that cost on a 300 by 300 grid of ones?
4. Suppose we name a square by its bottom-right cell instead. Which cells are finished by the time we get there?
5. Show `three-squares`, one neighbour at a time. Before the last part, ask: how big a square can end at the purple cell?
6. The left neighbour has side 2. Why can't the purple cell get side 3?
7. What goes in the top row and the first column, and why? Show `walk`, then step through it.
8. What if you only looked above and to the left? Show `without-diagonal`, then step through it.
9. All the numbers are in. Which one do you want, and what do you return?
10. Which rows do you still need when you start a new row?

## Traps

- **Leaving out the diagonal.** Ask: "Above and left both say 1. Can a square of side 2 still fail?" Let them run `diagonal-trap`.
- **Taking the longest run of ones.** Ask: "Is a run of four in one row a square of side four?" Let them run `wide-strip`.
- **Leaving old sides in a reused row.** Ask what a cell holding 0 should store. Let them run `stale-row-trap`.
- **Returning the side, not the area.** Ask what the largest number means. Let them run `example-1`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Taking the smallest of several values.

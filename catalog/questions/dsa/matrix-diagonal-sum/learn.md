## Pattern

Walk a square grid once, row by row, and add the cells that sit on a diagonal.

## Key insight

Each row holds exactly one cell on each diagonal. So one pass over the rows finds every diagonal cell. The only cell that can be found twice is the middle one, and only in a grid of odd size.

## Questions that lead there

1. Draw a four by four grid. Which row and column pairs lie on the first diagonal? Which lie on the second?
2. In row 2 of a five by five grid, which two columns hold diagonal cells?
3. Can the two diagonals share a cell when the size is even?
4. When the size is odd, which cell is shared, and where is it?
5. If you add each row's two diagonal cells, what do you still need to correct?

## Traps

- **Counting the middle cell twice.** Ask: "Which cell lies on both diagonals of a three by three grid? Does your sum add it once?" Let them run `shared-center-trap`.
- **Forgetting the one by one grid.** Ask: "How many diagonals does a single cell have, and how many cells do they share?" Let them run `one-cell-max`.
- **Mirror column off by one.** Ask: "For row 0 of a three by three grid, which column is the mirror of column 0?" Let them run `typical-three`.

## Prerequisites

- Nested loops over a grid.
- Using row and column indices, and reasoning about the last index of a row.

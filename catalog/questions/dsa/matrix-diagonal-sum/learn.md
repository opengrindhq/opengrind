## Pattern

Go straight to the cells that count: work out their columns from the row number, in one pass over the rows.

## Key insight

Each row holds exactly one cell from each diagonal, in columns `i` and `n - 1 - i`. The two are the same cell only in the middle row of an odd grid, so one correction at the end is enough.

## Questions that lead there

1. Show `question`. What do the row and column numbers have in common on the first diagonal? And on the second?
2. How would you use that to test every cell? Show `scan`, then step through it.
3. Why does the scan count the middle cell only once?
4. How many cells does the scan test in a 100 by 100 grid, and how many of them count?
5. How many diagonal cells does one row hold? Which columns are they in, for row `i`?
6. What happens if we just add those two for every row? Show `counted-twice`, then step through it.
7. The total is too big. By how much, and which cell is to blame?
8. How do you put it right? Show `walk`, then step through it.
9. Does a four by four grid need the same repair? Show `even`, then step through it.

## Traps

- **Counting the middle cell twice.** Ask: "Which cell lies on both diagonals of a three by three grid? Does your sum add it once?" Let them run `shared-center-trap`.
- **Taking a cell away from an even grid.** Ask: "Which cell is shared when there are four rows?" Let them run `even-four`.
- **Leaving out the one-cell grid.** Ask: "How many diagonals does a single cell lie on?" Let them run `one-cell-max`.
- **Second column off by one.** Ask: "In row 0 of a three by three grid, which column holds the second diagonal's cell?" Let them run `typical-three`.

## Prerequisites

- Reading a grid by row and column numbers that start at 0.
- Loops, and the number of the last column in a row of `n` cells.

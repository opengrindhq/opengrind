## Pattern

Prefix sums on a grid: build each submatrix's counts from the one a row above it, plus this row so far.

## Key insight

With the top-left cell fixed, every submatrix is the one ending a row higher plus one stretch of a single row. So each needs one new cell and an addition, not a recount.

## Questions that lead there

1. Show `question`. Why does the top-left cell alone not count?
2. Every submatrix must hold the top-left cell. What is left to choose, and how many choices are there?
3. How would you check them all with no cleverness? Show `recount`, then step through it.
4. At each step, how many cells were new? How many had been read before?
5. Show the first part of `split`. Take the last row away. Have we met what is left?
6. Show the blue part, then the orange part. How does the orange part change as we move one cell right?
7. Equal counts of X and Y: which single number tells you that?
8. When is that number 0 although the submatrix should not count? What else must we keep?
9. Show `walk`, then step through it. Before each step, ask for the sum of the two parts.
10. Which stored numbers does the next row read? So how much must the code keep?

## Traps

- **Counting a submatrix with no X.** Ask what X minus Y is for a block of dots. Let them run `dots-row`: checking only the difference returns 2, not 0.
- **Clearing the column totals at each new row.** Ask which cells the submatrix covers. Let them run `two-column`: the cleared totals return 0, not 1.
- **Adding only the current cell to its column.** The column then misses the cells to its left. Let them run `x-then-y`: it returns 0, not 1.
- **Scanning one row too few in the recount.** The bottom row belongs to the submatrix. Let them run `x-then-y`: it returns 0, not 1.

## Prerequisites

- Walking a grid row by row with two loops.
- Keeping a total while going along a list.

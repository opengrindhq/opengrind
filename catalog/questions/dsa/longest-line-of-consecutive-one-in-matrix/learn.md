## Pattern

Dynamic programming on a grid: for each cell, keep the length of the line that ends there, one table for each direction.

## Key insight

If a cell holds a one, the line that ends there is one longer than the line that ended at the cell just before it. That neighbour is already done, so nothing is walked twice.

## Questions that lead there

1. Show `question`. In which directions can a line run?
2. How would you find the longest line with no cleverness at all? Show `every-walk`, then step through it.
3. Which ones do those walks count more than once? How many steps is that for one row of 10,000 ones?
4. Show `one-longer` up to the line so far. That line is two long. The next cell on the diagonal holds a one: how long is the line that ends there? Now show one cell further.
5. What if that next cell held a zero?
6. For each of the four directions, which cell comes just before this one? Now show the four neighbours.
7. In what order should you fill the cells, so each neighbour is ready when you need it?
8. Show `fill-straight`, then step through it. Why does a length start again at one after a zero?
9. Show `fill-diagonal`, then step through it. Which cell gives the answer, and why can no line be missed?

## Traps

- **Only across and down.** Ask: "Can a line run down and to the right?" Let them run `diagonal-run`.
- **Forgetting down-left.** Ask: "Which way does a line go from the top right corner?" Let them run `anti-diagonal-4`.
- **Carrying a length past a zero.** Ask what length a cell holding a zero should have. Let them run `broken-row`.
- **No edge check in the first column.** In Python, column -1 is the last column, so the wrong cell is read with no error. Have them trace two rows, 0 0 1 and then 1 0 0, and ask which cell the first one of the second row reads.

## Prerequisites

- Two-dimensional grids, and nested loops over rows and columns.
- Building an answer for one cell from answers already worked out.

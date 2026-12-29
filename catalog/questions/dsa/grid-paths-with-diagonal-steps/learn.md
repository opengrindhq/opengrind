## Pattern

Dynamic programming over a grid, one column at a time, run once from the start and once from the end.

## Key insight

A cell can be entered only from the column before it, from at most three cells, so its count is the sum of theirs. For paths through one cell, count the ways in and the ways out separately, then multiply.

## Questions that lead there

1. Show `question`. Which column is a path in after its third step? Why?
2. How would you count the paths with no cleverness at all? Show `every-path`, then step through it.
3. Two paths meet at the same cell. What is the same about them from there on?
4. So what single number could you keep for each cell, in place of the paths themselves?
5. Which cells can step into `(x, y)`? What changes in the bottom row and in the top row?
6. In which order can you fill the grid, so that those counts are ready? Show `ways-in`, then step through it.
7. The count at `(a, b)` says how many paths arrive there. Do all of them get to the end?
8. How would you count the ways to finish from every cell? Show `ways-out`, then step through it.
9. You have 2 ways in and 2 ways out of a cell. How many whole paths is that, and why? Show `join`, then step through it.

## Traps

- **Letting a path leave the grid.** Ask: "With one row, how many paths can there be?" Let them run `one-row-trap`.
- **Adding the ways in and the ways out.** Ask how many ways out each way in can take. Let them run `narrow-trap`; the third example can't show this mistake, since 2 + 2 and 2 × 2 are equal.
- **Returning only the ways into the cell.** A path may arrive and have no steps left to come down. Let them run `wide-short`.
- **Counting every path that reaches the last column.** Only row 0 is the end. Let them run `two-columns-off`.
- **Keeping one column and overwriting it while reading it.** The row below already holds the new count. Let them run `deep-run`.

## Prerequisites

- Two-dimensional lists and nested loops.
- Taking the remainder of a sum and of a product.
- Recursion, for the first approach.

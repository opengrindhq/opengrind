A grid has `m` rows and `n` columns, and every cell starts at 0. Design a class that turns cells from 0 to 1 at random.

<figure data-figure="question"></figure>

Implement the class `Solution`:

- `Solution(m, n)` sets up the grid with every cell at 0.
- `flip()` picks a cell that is still 0, sets it to 1, and returns its position as `[row, column]`, counted from 0. Every cell that is still 0 must be equally likely.
- `reset()` sets every cell back to 0.

Use as few random draws as you can, and keep each call fast even when the grid is large.

Any valid set of answers is accepted. The outputs in the examples are one possible set.

## Constraints

- `1 <= m, n <= 10^4`
- At most 1000 calls are made to `flip` and `reset` in total.
- Every call to `flip` happens while at least one cell is still 0.

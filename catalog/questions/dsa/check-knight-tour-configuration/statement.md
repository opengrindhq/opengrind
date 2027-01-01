A knight stands on an `n` by `n` board. One knight move goes two squares along a row or column, then one square to the side. So the row changes by 1 and the column by 2, or the row by 2 and the column by 1.

A tour starts in the top-left square and visits every square exactly once, each time by a knight move.

You get an `n` by `n` grid of distinct integers from `0` to `n * n - 1`. `grid[row][col]` is the step at which the knight is on that square. Step 0 is where it starts.

<figure data-figure="question"></figure>

Return `true` if the grid records a valid tour: step 0 is in the top-left square, and every later step is one knight move from the step before it. Otherwise return `false`.

## Constraints

- `n == grid.length == grid[i].length`
- `3 <= n <= 7`
- `0 <= grid[row][col] < n * n`
- All integers in `grid` are different.

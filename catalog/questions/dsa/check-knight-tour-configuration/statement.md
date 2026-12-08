You have an `n` by `n` board and a knight that must visit every square exactly once. The knight starts in the top-left square. A knight move goes two squares in one direction and one square in a perpendicular direction, so the row and column change by 1 and 2 in some order.

You get an `n` by `n` grid of distinct integers from 0 to `n * n - 1`. `grid[row][col]` is the step at which the knight is on that square, counting from 0.

Return `true` if the grid records a valid tour: step 0 is in the top-left square, and every step after step 0 is a knight move from the step before it. Otherwise return `false`.

## Constraints

- `n == grid.length == grid[i].length`
- `3 <= n <= 7`
- `0 <= grid[row][col] < n * n`
- All integers in `grid` are unique.

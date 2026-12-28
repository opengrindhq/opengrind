An ant walks on `mat`, a grid of 0s and 1s with `N` rows and `N` columns. Row 0 is at the top and column 0 is at the left. The ant starts at row `start_row`, column `start_col`, facing east, toward larger column numbers.

<figure data-figure="question"></figure>

In one move, the ant does these in order:

1. It reads the cell it is on. On a 1 it turns 90 degrees right, and on a 0 it turns 90 degrees left. From east, right is south, toward larger row numbers.
2. It flips that cell: 0 becomes 1, and 1 becomes 0.
3. It steps one cell forward, the way it now faces.

Return the ant's position after `moves` moves, as `[row, column]`. If a step takes the ant outside the grid, it stops there: return `[-1, -1]`.

## Constraints

- `1 <= N <= 200`, and every row of `mat` has `N` values
- Each value in `mat` is 0 or 1
- `0 <= start_row < N` and `0 <= start_col < N`
- `0 <= moves <= 100000`

You are given a square `grid`, `n` rows by `n` columns. A `1` is a thief and a `0` is an empty cell. There is always at least one thief.

<figure data-figure="question"></figure>

Walk from the top-left cell `(0, 0)` to the bottom-right cell `(n - 1, n - 1)`. Each move goes one cell up, down, left or right. You may step on a thief.

The distance between two cells is the rows between them plus the columns between them: `|r1 - r2| + |c1 - c2|`. Thieves don't block it.

A route's safeness is the smallest distance from any cell on it to any thief. The first and last cells count too.

Return the largest safeness any route can have.

## Constraints

- `1 <= grid.length == n <= 400`
- `grid[i].length == n`
- `grid[i][j]` is `0` or `1`
- At least one cell is `1`

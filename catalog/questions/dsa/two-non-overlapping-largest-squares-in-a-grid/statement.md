You are given a grid of booleans with `n` rows and `m` columns. `grid[r][c]` is true when that cell is usable, and false when it is not.

A square of side `s` covers `s` rows by `s` columns of neighbouring cells, and all of them must be usable. Find two squares that have the same side and share no cell. They may touch.

Return the largest side for which two such squares exist. If there are none, even of side 1, return 0.

In the grid below, only one square of side 3 fits. Two squares of side 2 fit, so the answer is 2.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 300`
- `1 <= m <= 300`

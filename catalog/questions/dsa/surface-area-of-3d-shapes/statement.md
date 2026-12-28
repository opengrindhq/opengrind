You are given a square grid of integers, `grid`, with `n` rows and `n` columns. `grid[i][j]` is the height of the tower on cell `(i, j)`: that many unit cubes, stacked one on top of another. A height of 0 means the cell is empty.

Where two cubes touch face to face, they are glued together. Both of those faces are hidden and don't count. Every other face counts, including the bottom of each tower.

<figure data-figure="question"></figure>

Return the total surface area: the number of faces that count.

## Constraints

- `grid` is square: it has `n` rows, and each row has `n` values.
- `1 <= n <= 50`
- `0 <= grid[i][j] <= 50`

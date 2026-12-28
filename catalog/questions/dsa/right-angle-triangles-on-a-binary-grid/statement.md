You are given a grid of `m` rows and `n` columns. Every cell holds `0` or `1`.

Three cells that all hold `1` form a right triangle when one of them is in the same row as the second and in the same column as the third. The cells do not have to touch: there can be other cells between them, holding `0` or `1`.

<figure data-figure="question"></figure>

Return how many sets of three cells form a right triangle. The answer can be too big for a 32-bit integer.

In the examples a cell is written as `(row, column)`, counting from 0.

## Constraints

- `1 <= grid.length <= 1000`
- `1 <= grid[i].length <= 1000`, and every row has the same length
- `grid[i][j]` is `0` or `1`

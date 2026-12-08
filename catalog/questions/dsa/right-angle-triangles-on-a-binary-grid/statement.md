You are given a grid of `m` rows and `n` columns. Every cell holds `0` or `1`.

Three cells form a right triangle when one of them shares its row with a second cell and shares its column with the third cell. The three cells do not have to sit next to each other. All three cells must hold `1`.

In the examples a cell is written as `(row, column)`, counting from 0.

Return how many sets of three cells holding `1` form a right triangle.

## Constraints

- `1 <= grid.length <= 1000`
- `1 <= grid[i].length <= 1000`, and every row has the same length
- `0 <= grid[i][j] <= 1`

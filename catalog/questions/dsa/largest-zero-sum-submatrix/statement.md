You are given `matrix`, a grid of integers with `N` rows and `M` columns. `matrix[i][j]` is the cell in row `i` and column `j`, counting from 0.

A block is every cell where a run of consecutive rows crosses a run of consecutive columns. It can be a single cell or the whole grid. Its area is its number of rows times its number of columns.

Return the largest area of any block whose cells add up to 0. If no block adds up to 0, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N, M <= 50`, and every row has the same length
- `-10^5 <= matrix[i][j] <= 10^5`

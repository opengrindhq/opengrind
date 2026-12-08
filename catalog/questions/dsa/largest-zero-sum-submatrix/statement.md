Given a grid of integers (which may be negative) with `N` rows and `M` columns, find the largest block of cells whose values add up to 0. The grid is given as `matrix`, where `matrix[i][j]` is the cell in row `i` and column `j`, counting from 0.

A block is made of adjacent rows and adjacent columns: pick a run of consecutive rows and a run of consecutive columns, and take every cell where they cross. Its area is the number of rows times the number of columns.

Return the largest area of any block whose values add up to 0. If no block adds up to 0, return 0.

## Constraints

- `1 <= N, M <= 50`
- `-10^5 <= matrix[i][j] <= 10^5`

You get an integer matrix `mat` with `m` rows and `n` columns, and you may begin on any cell.

A move takes you from your current cell to a different cell that shares its row or its column. The landing cell must hold a value strictly larger than the cell you leave. Keep moving for as long as a legal move exists. Every cell you stand on counts, including the one you began on.

Return the largest number of cells you can visit in one walk of jumps.

## Constraints

- `1 <= m, n <= 10^5`
- `1 <= m * n <= 10^5`
- `-10^5 <= mat[i][j] <= 10^5`

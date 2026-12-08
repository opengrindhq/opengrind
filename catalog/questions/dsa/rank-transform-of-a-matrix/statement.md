You are given a grid of integers with `m` rows and `n` columns. Replace every value with a rank: an integer, starting at 1, that says how large the value is compared with the other values in its row and its column.

For any two cells that share a row or a column:

- A smaller value gets a smaller rank.
- Equal values get equal ranks.
- A larger value gets a larger rank.

Two cells that share neither a row nor a column have no rule between them. Give every cell the smallest rank it can have while all of these rules hold.

Return the new grid, with the same size as the input.

## Constraints

- `1 <= m, n <= 500`
- `-10^9 <= matrix[row][col] <= 10^9`

You are given a matrix with m rows and n columns. List all of its elements along its diagonals, one diagonal after another, alternating direction.

Call the cells whose row number plus column number is the same one diagonal, numbered by that sum. Start with diagonal 0, which is only the top-left cell. Then take diagonal 1, diagonal 2, and so on, up to the bottom-right cell.

Walk the cells of an odd-numbered diagonal from its top-right end down to its bottom-left end. Walk the cells of an even-numbered diagonal from its bottom-left end up to its top-right end.

Return the elements in the order you visit them.

## Constraints

- `m == mat.length`
- `n == mat[i].length`
- `1 <= m, n <= 10^4`
- `1 <= m * n <= 10^4`
- `-10^5 <= mat[i][j] <= 10^5`
